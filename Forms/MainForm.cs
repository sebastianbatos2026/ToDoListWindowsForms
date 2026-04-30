using Microsoft.EntityFrameworkCore;
using ToDoList_WindowsForms.Data;
using ToDoList_WindowsForms.Models;

namespace ToDoList_WindowsForms.Forms;

public class MainForm : Form
{
    private readonly int usuarioId;
    private readonly string nombreUsuario;
    private readonly DataGridView dgvTareas = new();
    private readonly ComboBox cboFiltro = new();
    private readonly Button btnNueva = new();
    private readonly Button btnEditar = new();
    private readonly Button btnEliminar = new();
    private readonly Button btnReporte = new();
    private readonly Button btnCerrarSesion = new();

    public MainForm(int usuarioId, string nombreUsuario)
    {
        this.usuarioId = usuarioId;
        this.nombreUsuario = nombreUsuario;

        Text = "Sistema de Tareas Pendientes";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 950;
        Height = 580;
        MinimumSize = new Size(850, 500);

        var lblTitulo = new Label
        {
            Text = $"Tareas de {nombreUsuario}",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            AutoSize = true,
            Left = 20,
            Top = 20
        };

        var lblFiltro = new Label { Text = "Filtrar por estado:", Left = 20, Top = 70, Width = 120 };
        cboFiltro.Left = 145;
        cboFiltro.Top = 65;
        cboFiltro.Width = 180;
        cboFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboFiltro.Items.AddRange(["Todos", "Pendiente", "En Proceso", "Realizado"]);
        cboFiltro.SelectedIndex = 0;
        cboFiltro.SelectedIndexChanged += async (_, _) => await CargarTareasAsync();

        btnNueva.Text = "Nueva";
        btnNueva.Left = 350;
        btnNueva.Top = 63;
        btnNueva.Width = 90;
        btnNueva.Click += async (_, _) => await NuevaTareaAsync();

        btnEditar.Text = "Editar";
        btnEditar.Left = 450;
        btnEditar.Top = 63;
        btnEditar.Width = 90;
        btnEditar.Click += async (_, _) => await EditarTareaAsync();

        btnEliminar.Text = "Eliminar";
        btnEliminar.Left = 550;
        btnEliminar.Top = 63;
        btnEliminar.Width = 90;
        btnEliminar.Click += async (_, _) => await EliminarTareaAsync();

        btnReporte.Text = "Reporte";
        btnReporte.Left = 650;
        btnReporte.Top = 63;
        btnReporte.Width = 90;
        btnReporte.Click += (_, _) => new ReporteForm(usuarioId, nombreUsuario).ShowDialog();

        btnCerrarSesion.Text = "Cerrar sesión";
        btnCerrarSesion.Left = 760;
        btnCerrarSesion.Top = 63;
        btnCerrarSesion.Width = 110;
        btnCerrarSesion.Click += (_, _) => Close();

        dgvTareas.Left = 20;
        dgvTareas.Top = 110;
        dgvTareas.Width = 890;
        dgvTareas.Height = 390;
        dgvTareas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvTareas.ReadOnly = true;
        dgvTareas.AllowUserToAddRows = false;
        dgvTareas.AllowUserToDeleteRows = false;
        dgvTareas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTareas.MultiSelect = false;
        dgvTareas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        Controls.AddRange([lblTitulo, lblFiltro, cboFiltro, btnNueva, btnEditar, btnEliminar, btnReporte, btnCerrarSesion, dgvTareas]);
        Load += async (_, _) => await CargarTareasAsync();
    }

    private async Task CargarTareasAsync()
    {
        await using var db = new AppDbContext();
        var query = db.Tareas.Where(t => t.UsuarioId == usuarioId);

        query = cboFiltro.SelectedItem?.ToString() switch
        {
            "Pendiente" => query.Where(t => t.Estado == EstadoTarea.Pendiente),
            "En Proceso" => query.Where(t => t.Estado == EstadoTarea.EnProceso),
            "Realizado" => query.Where(t => t.Estado == EstadoTarea.Realizado),
            _ => query
        };

        var tareas = await query
            .OrderBy(t => t.FechaLimite)
            .Select(t => new
            {
                t.Id,
                t.Descripcion,
                Estado = t.Estado == EstadoTarea.EnProceso ? "En Proceso" : t.Estado.ToString(),
                FechaLimite = t.FechaLimite.ToString("dd/MM/yyyy")
            })
            .ToListAsync();

        dgvTareas.DataSource = tareas;
        if (dgvTareas.Columns["Id"] != null)
        {
            dgvTareas.Columns["Id"].Visible = false;
        }
    }

    private int? ObtenerTareaSeleccionada()
    {
        if (dgvTareas.SelectedRows.Count == 0)
        {
            MessageBox.Show("Debe seleccionar una tarea.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }

        return Convert.ToInt32(dgvTareas.SelectedRows[0].Cells["Id"].Value);
    }

    private async Task NuevaTareaAsync()
    {
        using var form = new TareaForm(usuarioId);
        if (form.ShowDialog() == DialogResult.OK)
        {
            await CargarTareasAsync();
        }
    }

    private async Task EditarTareaAsync()
    {
        var tareaId = ObtenerTareaSeleccionada();
        if (tareaId == null) return;

        using var form = new TareaForm(usuarioId, tareaId.Value);
        if (form.ShowDialog() == DialogResult.OK)
        {
            await CargarTareasAsync();
        }
    }

    private async Task EliminarTareaAsync()
    {
        var tareaId = ObtenerTareaSeleccionada();
        if (tareaId == null) return;

        var respuesta = MessageBox.Show("¿Desea eliminar esta tarea?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (respuesta != DialogResult.Yes) return;

        await using var db = new AppDbContext();
        var tarea = await db.Tareas.FirstOrDefaultAsync(t => t.Id == tareaId.Value && t.UsuarioId == usuarioId);
        if (tarea != null)
        {
            db.Tareas.Remove(tarea);
            await db.SaveChangesAsync();
            await CargarTareasAsync();
        }
    }
}
