using Microsoft.EntityFrameworkCore;
using ToDoList_WindowsForms.Data;
using ToDoList_WindowsForms.Models;
using ToDoList_WindowsForms.Services;

namespace ToDoList_WindowsForms.Forms;

public class RegisterForm : Form
{
    private readonly TextBox txtUsuario = new();
    private readonly TextBox txtPassword = new();
    private readonly TextBox txtConfirmar = new();
    private readonly Button btnGuardar = new();

    public RegisterForm()
    {
        Text = "Registro de Usuario";
        StartPosition = FormStartPosition.CenterParent;
        Width = 430;
        Height = 320;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblTitulo = new Label
        {
            Text = "Crear Usuario",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            AutoSize = true,
            Left = 130,
            Top = 25
        };

        var lblUsuario = new Label { Text = "Usuario:", Left = 45, Top = 90, Width = 110 };
        txtUsuario.Left = 170;
        txtUsuario.Top = 85;
        txtUsuario.Width = 190;

        var lblPassword = new Label { Text = "Contraseña:", Left = 45, Top = 130, Width = 110 };
        txtPassword.Left = 170;
        txtPassword.Top = 125;
        txtPassword.Width = 190;
        txtPassword.UseSystemPasswordChar = true;

        var lblConfirmar = new Label { Text = "Confirmar:", Left = 45, Top = 170, Width = 110 };
        txtConfirmar.Left = 170;
        txtConfirmar.Top = 165;
        txtConfirmar.Width = 190;
        txtConfirmar.UseSystemPasswordChar = true;

        btnGuardar.Text = "Guardar";
        btnGuardar.Left = 170;
        btnGuardar.Top = 210;
        btnGuardar.Width = 100;
        btnGuardar.Click += BtnGuardar_Click;

        Controls.AddRange([lblTitulo, lblUsuario, txtUsuario, lblPassword, txtPassword, lblConfirmar, txtConfirmar, btnGuardar]);
    }

    private async void BtnGuardar_Click(object? sender, EventArgs e)
    {
        var usuario = txtUsuario.Text.Trim();
        var password = txtPassword.Text.Trim();
        var confirmar = txtConfirmar.Text.Trim();

        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Debe completar todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (password != confirmar)
        {
            MessageBox.Show("Las contraseñas no coinciden.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await using var db = new AppDbContext();
        var existe = await db.Usuarios.AnyAsync(u => u.NombreUsuario == usuario);

        if (existe)
        {
            MessageBox.Show("Ese usuario ya existe.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var nuevoUsuario = new Usuario
        {
            NombreUsuario = usuario,
            PasswordHash = PasswordService.HashPassword(password)
        };

        db.Usuarios.Add(nuevoUsuario);
        await db.SaveChangesAsync();

        MessageBox.Show("Usuario registrado correctamente.", "Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Close();
    }
}
