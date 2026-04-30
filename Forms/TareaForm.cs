using Microsoft.EntityFrameworkCore;
using ToDoList_WindowsForms.Data;
using ToDoList_WindowsForms.Models;

namespace ToDoList_WindowsForms.Forms;

public class TareaForm : Form
{
    private readonly int usuarioId;
    private readonly int? tareaId;
    private readonly TextBox txtDescripcion = new();
    private readonly ComboBox cboEstado = new();
    private readonly DateTimePicker dtpFechaLimite = new();
    private readonly Button btnGuardar = new();
    private readonly Button btnCancelar = new();

    public TareaForm(int usuarioId, int? tareaId = null)
    {
        this.usuarioId = usuarioId;
        this.tareaId = tareaId;

        Text = tareaId == null ? "Nueva Tarea" : "Editar Tarea";
        StartPosition = FormStartPosition.CenterParent;
        Width = 520;
        Height = 340;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblDescripcion = new Label { Text = "Descripción:", Left = 35, Top = 35, Width = 110 };
        txtDescripcion.Left = 150;
        txtDescripcion.Top = 30;
        txtDescripcion.Width = 300;
        txtDescripcion.Height = 80;
        txtDescripcion.Multiline = true;

        var lblEstado = new Label { Text = "Estado:", Left = 35, Top = 135, Width = 110 };
        cboEstado.Left = 150;
        cboEstado.Top = 130;
        cboEstado.Width = 180;
        cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEstado.DataSource = Enum.GetValues(typeof(EstadoTarea));

        var lblFecha = new Label { Text = "Fecha límite:", Left = 35, Top = 180, Width = 110 };
        dtpFechaLimite.Left = 150;
        dtpFechaLimite.Top = 175;
        dtpFechaLimite.Width = 180;
        dtpFechaLimite.Format = DateTimePickerFormat.Short;

        btnGuardar.Text = "Guardar";
        btnGuardar.Left = 150;
        btnGuardar.Top = 230;
        btnGuardar.Width = 100;
        btnGuardar.Click += BtnGuardar_Click;

        btnCancelar.Text = "Cancelar";
        btnCancelar.Left = 260;
        btnCancelar.Top = 230;
        btnCancelar.Width = 100;
        btnCancelar.Click += (_, _) => Close();

        Controls.AddRange([lblDescripcion, txtDescripcion, lblEstado, cboEstado, lblFecha, dtpFechaLimite, btnGuardar, btnCancelar]);
        Load += async (_, _) => await CargarTareaAsync();
    }

    private async Task CargarTareaAsync()
    {
        if (tareaId == null) return;

        await using var db = new AppDbContext();
        var tarea = await db.Tareas.FirstOrDefaultAsync(t => t.Id == tareaId.Value && t.UsuarioId == usuarioId);
        if (tarea == null)
        {
            MessageBox.Show("No se encontró la tarea seleccionada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return;
        }

        txtDescripcion.Text = tarea.Descripcion;
        cboEstado.SelectedItem = tarea.Estado;
        dtpFechaLimite.Value = tarea.FechaLimite;
    }

    private async void BtnGuardar_Click(object? sender, EventArgs e)
    {
        var descripcion = txtDescripcion.Text.Trim();
        if (string.IsNullOrWhiteSpace(descripcion))
        {
            MessageBox.Show("Debe escribir la descripción de la tarea.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await using var db = new AppDbContext();
        Tarea tarea;

        if (tareaId == null)
        {
            tarea = new Tarea { UsuarioId = usuarioId };
            db.Tareas.Add(tarea);
        }
        else
        {
            tarea = await db.Tareas.FirstOrDefaultAsync(t => t.Id == tareaId.Value && t.UsuarioId == usuarioId)
                ?? throw new InvalidOperationException("Tarea no encontrada.");
        }

        tarea.Descripcion = descripcion;
        tarea.Estado = (EstadoTarea)cboEstado.SelectedItem!;
        tarea.FechaLimite = dtpFechaLimite.Value.Date;

        await db.SaveChangesAsync();
        DialogResult = DialogResult.OK;
        Close();
    }
}
