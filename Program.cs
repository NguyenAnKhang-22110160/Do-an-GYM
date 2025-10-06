using System;
using System.Windows.Forms;
using GYM.DAL;
using GYM.BAL;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using static System.Windows.Forms.DataFormats;

namespace GYM
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Setup configuration
                var configuration = new ConfigurationBuilder()
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                // Setup dependency injection
                var services = new ServiceCollection();
                ConfigureServices(services, configuration);
                ServiceProvider = services.BuildServiceProvider();

                // Run main form - sử dụng Form1 (tên mặc định)
                var mainForm = ServiceProvider.GetRequiredService<Form1>();
                Application.Run(mainForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi động ứng dụng: {ex.Message}", "Lỗi",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Register configuration
            services.AddSingleton(configuration);

            // Register DAL (Data Access Layer)
            services.AddSingleton<Neo4jDataAccess>();
            services.AddScoped<PersonRepository>();
            services.AddScoped<ProductRepository>();
            services.AddScoped<TransactionRepository>();
            services.AddScoped<ClassRepository>();
            services.AddScoped<TrainingSessionRepository>();
            services.AddScoped<ReviewRepository>();
            services.AddScoped<CategoryRepository>();
            services.AddScoped<OrganizationRepository>();
            services.AddScoped<WarehouseRepository>();

            // Register BAL (Business Access Layer)
            services.AddScoped<PersonService>();
            services.AddScoped<ProductServices>();
            services.AddScoped<TransactionServices>();
            services.AddScoped<ClassServices>();
            services.AddScoped<TrainingSessionServices>();
            services.AddScoped<ReviewServices>();
            services.AddScoped<MemberServices>();
            services.AddScoped<SupplierServices>();
            services.AddScoped<DashboardServices>();
            services.AddScoped<CategoryServices>();
            services.AddScoped<OrganizationServices>();
            services.AddScoped<WarehouseServices>();

            // Register Forms
            services.AddTransient<Form1>();
        }
    }
}