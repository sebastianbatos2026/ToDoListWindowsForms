using ToDoList_WindowsForms.Data;
using ToDoList_WindowsForms.Forms;

namespace ToDoList_WindowsForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using (var db = new AppDbContext())
        {
            db.Database.EnsureCreated();
        }

        Application.Run(new LoginForm());
    }
}
