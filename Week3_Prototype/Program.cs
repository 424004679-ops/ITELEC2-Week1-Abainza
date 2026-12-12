
namespace Week3_Prototype;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using LoginForm loginForm = new LoginForm();

        if (loginForm.ShowDialog() == DialogResult.OK)
        {
            Application.Run(
                new DashboardForm(loginForm.SignedInUsername)
            );
        }
    }
}
