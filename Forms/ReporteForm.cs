using System.Text;
using Microsoft.EntityFrameworkCore;
using ToDoList_WindowsForms.Data;
using ToDoList_WindowsForms.Models;

namespace ToDoList_WindowsForms.Forms;

public class ReporteForm : Form
{
    private readonly int usuarioId;
    private readonly string nombreUsuario;
    private readonly RichTextBox rtbReporte = new();
    private readonly Button btnActualizar = new();
    private readonly Button btnExportar = new();
    private readonly Button btnCerrar = new();

    public ReporteForm(int usuarioId, string nombreUsuario)
    {
        this.usuarioId = usuarioId;
        this.nombreUsuario = nombreUsuario;

        Text = "Reporte de Tareas por Estado";
        StartPosition = FormStartPosition.CenterParent;
        Width = 720;
        Height = 560;
        MinimumSize = new Size(620, 460);

        var lblTitulo = new Label
        {
            Text = $"Reporte de tareas - {nombreUsuario}",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            AutoSize = true,
            Left = 20,
            Top = 20
        };

        btnActualizar.Text = "Actualizar";
        btnActualizar.Left = 20;
        btnActualizar.Top = 65;
        btnActualizar.Width = 100;
        btnActualizar.Click += async (_, _) => await GenerarReporteAsync();

        btnExportar.Text = "Exportar TXT";
        btnExportar.Left = 130;
        btnExportar.Top = 65;
        btnExportar.Width = 110;
        btnExportar.Click += (_, _) => ExportarReporte();

        btnCerrar.Text = "Cerrar";
        btnCerrar.Left = 250;
        btnCerrar.Top = 65;
        btnCerrar.Width = 90;
        btnCerrar.Click += (_, _) => Close();

        rtbReporte.Left = 20;
        rtbReporte.Top = 110;
        rtbReporte.Width = 660;
        rtbReporte.Height = 380;
        rtbReporte.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbReporte.ReadOnly = true;
        rtbReporte.Font = new Font("Consolas", 11);

        Controls.AddRange([lblTitulo, btnActualizar, btnExportar, btnCerrar, rtbReporte]);
        Load += async (_, _) => await GenerarReporteAsync();
    }

    private async Task GenerarReporteAsync()
    {
        await using var db = new AppDbContext();
        var tareas = await db.Tareas
            .Where(t => t.UsuarioId == usuarioId)
            .OrderBy(t => t.Estado)
            .ThenBy(t => t.FechaLimite)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("SISTEMA DE TAREAS PENDIENTES");
        sb.AppendLine($"Usuario: {nombreUsuario}");
        sb.AppendLine($"Fecha de generación: {DateTime.Now:dd/MM/yyyy hh:mm tt}");
        sb.AppendLine(new string('-', 60));
        sb.AppendLine();

        AgregarGrupo(sb, "Tareas Listas", tareas.Where(t => t.Estado == EstadoTarea.Pendiente));
        AgregarGrupo(sb, "Tareas En Proceso", tareas.Where(t => t.Estado == EstadoTarea.EnProceso));
        AgregarGrupo(sb, "Tareas Finalizadas", tareas.Where(t => t.Estado == EstadoTarea.Realizado));

        rtbReporte.Text = sb.ToString();
    }

    private static void AgregarGrupo(StringBuilder sb, string titulo, IEnumerable<Tarea> tareas)
    {
        sb.AppendLine(titulo);
        sb.AppendLine(new string('-', titulo.Length));

        var lista = tareas.ToList();
        if (lista.Count == 0)
        {
            sb.AppendLine("  - No hay tareas registradas.");
        }
        else
        {
            foreach (var tarea in lista)
            {
                sb.AppendLine($"  - {tarea.Descripcion} | Fecha límite: {tarea.FechaLimite:dd/MM/yyyy}");
            }
        }

        sb.AppendLine();
    }

    private void ExportarReporte()
    {
        using var saveFileDialog = new SaveFileDialog
        {
            Filter = "Archivo de texto (*.txt)|*.txt",
            FileName = $"Reporte_Tareas_{nombreUsuario}_{DateTime.Now:yyyyMMdd}.txt"
        };

        if (saveFileDialog.ShowDialog() == DialogResult.OK)
        {
            File.WriteAllText(saveFileDialog.FileName, rtbReporte.Text, Encoding.UTF8);
            MessageBox.Show("Reporte exportado correctamente.", "Reporte", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
