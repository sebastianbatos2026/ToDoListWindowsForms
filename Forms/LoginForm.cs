using Microsoft.EntityFrameworkCore;
using ToDoList_WindowsForms.Data;
using ToDoList_WindowsForms.Services;

namespace ToDoList_WindowsForms.Forms;

public class LoginForm : Form
{
    private readonly TextBox txtUsuario = new();
    private readonly TextBox txtPassword = new();
    private readonly Button btnLogin = new();
    private readonly Button btnRegistro = new();

    public LoginForm()
    {
        Text = "Sistema de Tareas Pendientes - Login";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 420;
        Height = 280;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblTitulo = new Label
        {
            Text = "Inicio de Sesión",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            AutoSize = true,
            Left = 120,
            Top = 25
        };

        var lblUsuario = new Label { Text = "Usuario:", Left = 55, Top = 85, Width = 100 };
        txtUsuario.Left = 160;
        txtUsuario.Top = 80;
        txtUsuario.Width = 190;

        var lblPassword = new Label { Text = "Contraseña:", Left = 55, Top = 125, Width = 100 };
        txtPassword.Left = 160;
        txtPassword.Top = 120;
        txtPassword.Width = 190;
        txtPassword.UseSystemPasswordChar = true;

        btnLogin.Text = "Entrar";
        btnLogin.Left = 160;
        btnLogin.Top = 165;
        btnLogin.Width = 90;
        btnLogin.Click += BtnLogin_Click;

        btnRegistro.Text = "Registrarse";
        btnRegistro.Left = 260;
        btnRegistro.Top = 165;
        btnRegistro.Width = 90;
        btnRegistro.Click += (_, _) => new RegisterForm().ShowDialog();

        Controls.AddRange([lblTitulo, lblUsuario, txtUsuario, lblPassword, txtPassword, btnLogin, btnRegistro]);
    }

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        var usuario = txtUsuario.Text.Trim();
        var password = txtPassword.Text.Trim();

        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Debe completar usuario y contraseña.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await using var db = new AppDbContext();
        var user = await db.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == usuario);

        if (user == null || !PasswordService.VerifyPassword(password, user.PasswordHash))
        {
            MessageBox.Show("Usuario o contraseña incorrectos.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Hide();
        using var mainForm = new MainForm(user.Id, user.NombreUsuario);
        mainForm.ShowDialog();
        Show();
        txtPassword.Clear();
    }
}
