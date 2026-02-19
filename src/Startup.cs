using AbsenceManagementSystem.src.Db;
using AbsenceManagementSystem.src.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AbsenceManagementSystem.src;

static class Startup
{
    public static ServiceProvider Setup()
    {
        var serviceProvider = new ServiceCollection();

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("src/appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        if (configuration["DbConnectionString"] is null)
            throw new NullReferenceException("DbConnectionString is empty in appconfig");

        serviceProvider.AddDbContext<AmsContext>(options => options.UseMySQL(configuration["DbConnectionString"]!));

        serviceProvider.AddScoped<IEmployeeRepository, EmployeeRepository>();
        serviceProvider.AddScoped<ILeaveRepository, LeaveRepository>();

        serviceProvider.AddScoped<IReportGenerator, ReportGenerator>();
        serviceProvider.AddScoped<IEmployeeService, EmployeeService>();

        serviceProvider.AddScoped<IAbsenceManagementSystem, AbsenceManagementSystem>();

        var provider = serviceProvider.BuildServiceProvider();
        
        using (var scope = provider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AmsContext>();
            context.Database.EnsureCreated();
        }

        return provider;
    }
}