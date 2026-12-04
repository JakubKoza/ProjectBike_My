using Microsoft.Extensions.DependencyInjection;
using ProjectBike.Abstractions;
using ProjectBike.DataAccess.Memory;
using ProjectBike.DataAccess.Memory.Repositories;
using ProjectBike.ServiceAbstractions;
using ProjectBike.Services;
using System.Windows;

namespace ProjectBike.Desktop;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        services.AddWpfBlazorWebView();
#if DEBUG
        services.AddBlazorWebViewDeveloperTools();
#endif

        // Warstwa danych i serwisów
        services.AddSingleton<MemoryDbContext>();
        services.AddSingleton<IUnitOfWork, UnitOfWorkMemory>();
        services.AddSingleton<IBikeRepository, BikeRepositoryMemory>();
        services.AddSingleton<IClientRepository, ClientRepositoryMemory>();
        services.AddSingleton<IRentalRepository, RentalRepositoryMemory>();
        services.AddSingleton<IEmployeesRepository, EmployeesRepositoryMemory>();

        services.AddSingleton<IBikeService, BikeService>();
        services.AddSingleton<IClientService, ClientService>();
        services.AddSingleton<IRentalService, RentalService>();
        services.AddSingleton<IEmployeeService, EmployeeService>();
        services.AddSingleton<IDataSeeder, DataSeeder>();

        var serviceProvider = services.BuildServiceProvider();

        // Zasianie przykładowych danych
        serviceProvider.GetRequiredService<IDataSeeder>().Seed();

        Resources.Add("services", serviceProvider);
    }
}
