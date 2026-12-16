
namespace Week3_Prototype;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        while (true)
        {
            using LoginForm loginForm = new LoginForm();

            if (loginForm.ShowDialog() != DialogResult.OK)
            {
                break;
            }

            using DashboardForm dashboard =
                new DashboardForm(loginForm.SignedInUsername);

            Application.Run(dashboard);
        }
    }
}
