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
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() != DialogResult.OK)
                    return;

                connectionString = loginForm.ConnectionString;
            }

            var services = new ServiceCollection();

            services.AddDbContextFactory<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddTransient<Form1>();

            var serviceProvider = services.BuildServiceProvider();

            using (serviceProvider)
            {
                Application.Run(
                    serviceProvider.GetRequiredService<Form1>());
            }
        }
    }
}