using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WinFormsApp1.Data;
using WinFormsApp1.Services;

namespace WinFormsApp1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            string connectionString;
            string userLogin;
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() != DialogResult.OK)
                    return;
                userLogin = loginForm.UserLogin;
                connectionString = loginForm.ConnectionString;
            }

            var services = new ServiceCollection();

            services.AddDbContextFactory<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddTransient<Form1>(provider =>
        new Form1(
            provider.GetRequiredService<IDbContextFactory<AppDbContext>>(),
            userLogin
        ));

            var serviceProvider = services.BuildServiceProvider();

            using (serviceProvider)
            {
                var form = serviceProvider.GetRequiredService<Form1>();

                Application.Run(form);
            }
        }
    }
}