using App.Repositorio.Configuration;
using App.Repositorio.Controllers;
using App.Repositorio.Infrastructure;
using App.Repositorio.Models;
using App.Repositorio.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace App.Repositorio.Test;

public static class InitialFunctionalityTest
{
    public static void Launch()
    {
        //TEST DE FUNCIONAMIENTO

        // Cargar configuración
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Local.json", optional: true)
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DataUseConfig:StorageType"] = "Memory"
            })
            .Build();

        // Obtener cadena de conexión
        var connectionString =
            configuration.GetConnectionString("MySql")
            ?? throw new InvalidOperationException(
                "No se ha encontrado la cadena de conexión MySql.");

        // Configurar servicios
        var services = new ServiceCollection();

        services.Configure<DataUseConfig>(configuration.GetSection(DataUseConfig.SectionName));

        services.AddNobelsDatabase(connectionString);
        //AddSingleton una sola instancia durante el funcionamiento
        services.AddSingleton<NobelsMemoryRepository>();
        services.AddScoped<NobelsDataBaseRepository>();
        services.AddScoped<DataController>();

        // Crear proveedor de servicios
        using var serviceProvider = services.BuildServiceProvider();

        // Crear ámbito
        using var scope = serviceProvider.CreateScope();

        // Obtener UN SOLO controlador
        DataController controlador =
            scope.ServiceProvider.GetRequiredService<DataController>();

        // --------------------------------------------------
        // 1. Comprobar que MySQL está vacío
        // --------------------------------------------------

        configuration["DataUseConfig:StorageType"] = "MySql";
        configuration.Reload();

        var datosBd = controlador.GetAll();

        if (datosBd.Count > 0)
        {
            Console.WriteLine(
                "La base de datos ya contiene datos. " +
                "Vacíando la tabla antes de realizar esta prueba.");

            // controlador.TempTableDelete();
            return;
        }

        // --------------------------------------------------
        // 2. Cambiar a memoria
        // --------------------------------------------------

        configuration["DataUseConfig:StorageType"] = "Memory";
        configuration.Reload();

        Console.WriteLine("Modo de almacenamiento: Memoria");

        // --------------------------------------------------
        // 3. Cargar CSV
        // --------------------------------------------------

        var csvFilePath = Path.Combine(
            AppContext.BaseDirectory,
            "nobel.csv");

        var nobelCsv =
            NobelsCsvLoader.LoadNovelsFromCsv(csvFilePath);

        foreach (var nobel in nobelCsv)
        {
            controlador.Insert(nobel);
        }

        Console.WriteLine($"Se han cargado {nobelCsv.Count} registros.");

        // --------------------------------------------------
        // 4. Mostrar datos en memoria
        // --------------------------------------------------

        Console.WriteLine("\n========== DATOS EN MEMORIA ==========\n");

        var nobelMemoria = controlador.GetAll();

        foreach (Nobels nobel in nobelMemoria)
        {
            MostrarNobel(nobel);
        }

        // --------------------------------------------------
        // 5. Insertar un Nobel inventado
        // --------------------------------------------------

        var nuevoId = nobelMemoria.Max(n => n.Id) + 1;

        var nuevoNobel = new Nobels
        {
            Id = nuevoId,
            Anyo = 2026,
            Categoria = "Literature",
            Premio = "Premio Nobel de Literatura",
            Motivacion = "Por su extraordinaria contribución a la literatura.",
            PorcentajePremio = "1/1",
            IdGalardonado = 9999,
            TipoGalardonado = "Individual",
            NombreCompleto = "Juan Ejemplo",
            FechaNacimiento = new DateTime(1980, 5, 15),
            CiudadNacimiento = "Madrid",
            PaisNacimiento = "España",
            Sexo = "Male",
            NombreOrganizacion = null,
            CiudadOrganizacion = null,
            PaisOrganizacion = null,
            FechaMuerte = null,
            CiudadMuerte = null,
            PaisMuerte = null
        };

        controlador.Insert(nuevoNobel);

        Console.WriteLine("\n========== NUEVO NOBEL ==========\n");

        var nuevoNobelCargado = controlador.GetById(nuevoId);

        if (nuevoNobelCargado != null)
            MostrarNobel(nuevoNobelCargado);

        // --------------------------------------------------
        // 6. Sincronizar memoria con MySQL
        // --------------------------------------------------

        Console.WriteLine("\nSincronizando memoria con MySQL...");

        controlador.SyncMemoryDb();

        Console.WriteLine("Sincronización terminada.");

        // --------------------------------------------------
        // 7. Cambiar a MySQL
        // --------------------------------------------------

        configuration["DataUseConfig:StorageType"] = "MySql";
        configuration.Reload();

        Console.WriteLine("\nModo de almacenamiento: MySql");

        // --------------------------------------------------
        // 8. Consultar datos de MySQL
        // --------------------------------------------------

        Console.WriteLine("\n========== DATOS DE MYSQL ==========\n");

        var nobelMySql = controlador.GetAll();

        foreach (var nobel in nobelMySql)
        {
            MostrarNobel(nobel);
        }

        Console.WriteLine(
            $"\nTotal de registros en MySQL: {nobelMySql.Count}");

        Console.WriteLine("\nPrueba finalizada.");
        return;
        
    }

    // --------------------------------------------------
    // MÉTODO PARA MOSTRAR UN NOBEL
    // --------------------------------------------------
    private static void MostrarNobel(Nobels nobel)
    {
        Console.WriteLine("-----------------------------------");
        Console.WriteLine($"Id: {nobel.Id}");
        Console.WriteLine($"Año: {nobel.Anyo}");
        Console.WriteLine($"Categoría: {nobel.Categoria}");
        Console.WriteLine($"Premio: {nobel.Premio}");
        Console.WriteLine($"Motivación: {nobel.Motivacion}");
        Console.WriteLine($"Porcentaje: {nobel.PorcentajePremio}");
        Console.WriteLine($"Id galardonado: {nobel.IdGalardonado}");
        Console.WriteLine($"Tipo: {nobel.TipoGalardonado}");
        Console.WriteLine($"Nombre: {nobel.NombreCompleto}");
        Console.WriteLine($"Nacimiento: {nobel.FechaNacimiento}");
        Console.WriteLine($"Ciudad nacimiento: {nobel.CiudadNacimiento}");
        Console.WriteLine($"País nacimiento: {nobel.PaisNacimiento}");
        Console.WriteLine($"Sexo: {nobel.Sexo}");
        Console.WriteLine($"Organización: {nobel.NombreOrganizacion}");
        Console.WriteLine($"Ciudad organización: {nobel.CiudadOrganizacion}");
        Console.WriteLine($"País organización: {nobel.PaisOrganizacion}");
        Console.WriteLine($"Fallecimiento: {nobel.FechaMuerte}");
        Console.WriteLine($"Ciudad fallecimiento: {nobel.CiudadMuerte}");
        Console.WriteLine($"País fallecimiento: {nobel.PaisMuerte}");
    }
}