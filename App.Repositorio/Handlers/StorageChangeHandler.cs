
using App.Repositorio.Configuration;
using App.Repositorio.Controllers;
using App.Repositorio.Infrastructure;
using App.Repositorio.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace App.Repositorio.Handlers;

//StorageChangeHandler Atiende los cambios de tipo de almacenamiento
//IHostedService nos premite tener este handler activo todo el tiempo de ejecucion de la api
public class StorageChangeHandler : IHostedService, IDisposable
{
    // Guarda el monitor; readonly impide reasignar este campo fuera del constructor
    private readonly IOptionsMonitor<DataUseConfig> _optionsMonitor;
    // Guarda la suscripción para cancelarla después
    private IDisposable? _subscription;

    //nos permite generar un scope
    private readonly IServiceScopeFactory _scopeFactory;

    private string _previousStorageType;

    //Control para que no se ejecuten peticiones durante la transición entre almacenamientos
    private readonly StorageTransitionLock _transitionLock;
    private readonly DataUseService _dataUseService;

    public StorageChangeHandler(IOptionsMonitor<DataUseConfig> optionsMonitor, IServiceScopeFactory scopeFactory, 
        StorageTransitionLock transitionLock, DataUseService dataUseService)
    {
        _optionsMonitor = optionsMonitor;
        //Guardamos el almacenamiento inicial
        _previousStorageType = optionsMonitor.CurrentValue.StorageType;
        _scopeFactory = scopeFactory;
        _transitionLock = transitionLock;
        _dataUseService = dataUseService;
    }

    //Al iniciar queda obsrvando cambios en el tipo de almacenamiento
    public Task StartAsync(CancellationToken cancellationToken)
    {
        _subscription = _optionsMonitor.OnChange((newConfig, name) =>
        {
            string newStorageType = newConfig.StorageType;
            //Si ya estamos nada
            if (_previousStorageType == newStorageType) { return; }

            lock (_transitionLock.SyncRoot)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    //Generamos el scope de DataController
                    var dataController = scope.ServiceProvider.GetRequiredService<DataController>();

                    //Controlamos el cambio de memoria a DDBB y viceversa
                    if (_previousStorageType == "Memory" && newStorageType == "MySql")
                    {
                        dataController.DaoMemoryToDataBase();
                    }
                    else if (_previousStorageType == "MySql" && newStorageType == "Memory")
                    {
                        dataController.DaoDataBaseToMemory();
                    }

                    _previousStorageType = newStorageType;

                    Console.WriteLine(
                        $"Almacenamiento cambiado: {newStorageType}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"Error al cambiar el almacenamiento: {ex.Message}");
                    try
                    {
                        // Restaurar el almacenamiento anterior
                        _dataUseService.SetStorageType(_previousStorageType);

                        Console.WriteLine(
                            $"Se ha restaurado el almacenamiento: {_previousStorageType}");
                    }
                    catch (Exception restoreEx)
                    {
                        Console.WriteLine(
                            $"Error al restaurar la configuración: {restoreEx.Message}");
                    }
                }
            }
        });

        return Task.CompletedTask;
    }


    public Task StopAsync(CancellationToken cancellationToken)
    {
        _subscription?.Dispose();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _subscription?.Dispose();
    }
}
