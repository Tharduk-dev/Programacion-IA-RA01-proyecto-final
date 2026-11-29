
using App.Models.Models;
using App.consola.Services;

namespace App.consola.menus;

public static class NobelMenu
{
    public static void Inicio(CurrentUser? currentUser)
    {
        MainMenu.Header(currentUser);

        Console.WriteLine("================================");
        Console.WriteLine("      GESTIÓN PREMIOS NOBEL");
        Console.WriteLine("================================");
        Console.WriteLine("1. Crear registro");
        Console.WriteLine("2. Consultar todos");
        Console.WriteLine("3. Buscar mediante filtros");
        Console.WriteLine("4. Actualizar registro");
        Console.WriteLine("5. Eliminar registro por ID");
        Console.WriteLine("0. Volver al menú principal");

        Console.Write("\nSelecciona una opción: ");
    }

    public static async Task MenuConsultasAsync(ProtectedApiClient apiClient, CurrentUser currentUser)
    {
        bool volver = false;

        while (!volver)
        {
            Inicio(currentUser);

            switch (Console.ReadLine()?.Trim())
            {
                case "2":
                    await ConsultarPaginadoAsync(apiClient, currentUser);
                    break;

                case "3":
                    await BuscarConFiltrosAsync(apiClient, currentUser);
                    break;

                case "4":
                    await ActualizarPorIdAsync(apiClient, currentUser);
                    break;

                case "5":
                    await EliminarPorIdAsync(apiClient, currentUser);
                    break;

                case "0":
                    volver = true;
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    public static void MostrarResultados(NobelsPagedResult resultado,CurrentUser currentUser)
    {
        MainMenu.Header(currentUser);

        Console.WriteLine("========== PREMIOS NOBEL ==========");
        Console.WriteLine(
            $"{"ID",-6} {"AÑO",-6} {"CATEGORÍA",-16} " +
            $"{"PREMIO",-53} {"PORCENTAJE",-10} {"ID GAL.",-8} " +
            $"{"TIPO GAL.",-14} {"NOMBRE COMPLETO"}");

        Console.WriteLine(new string('-', 142));

        foreach (var nobel in resultado.Items)
        {
            Console.WriteLine(
                $"{nobel.Id,-6} " +
                $"{nobel.Anyo,-6} " +
                $"{nobel.Categoria,-16} " +
                $"{nobel.Premio,-60} " +
                $"{nobel.PorcentajePremio,-10} " +
                $"{nobel.IdGalardonado,-8} " +
                $"{nobel.TipoGalardonado,-14} " +
                $"{nobel.NombreCompleto}");
        }

        Console.WriteLine();
        Console.WriteLine("-----------------------------------");
        Console.WriteLine("A. Página anterior");
        Console.WriteLine("S. Página siguiente");
        Console.WriteLine("0. Volver");
        Console.Write("\nSelecciona una opción: ");
    }

    //Consultar todos
    public static async Task ConsultarPaginadoAsync(ProtectedApiClient apiClient, CurrentUser currentUser, NobelsFilter? filters = null)
    {
        const int pageSize = 20;
        int page = 1;

        while (true)
        {
            try
            {
                var resultado = await apiClient.GetNobelsPagedAsync(
                    page, pageSize, filters);

                if (resultado is null)
                {
                    Console.WriteLine("No se han podido obtener los resultados.");
                    return;
                }

                if (resultado.TotalRecords == 0)
                {
                    MainMenu.Header(currentUser);
                    Console.WriteLine("No se han encontrado premios Nobel.");
                    Console.WriteLine("\nPulsa una tecla para volver.");
                    Console.ReadKey();
                    return;
                }

                MostrarResultados(resultado, currentUser);

                switch (Console.ReadLine()?.Trim().ToUpperInvariant())
                {
                    case "A":
                        if (page > 1)
                            page--;
                        break;

                    case "S":
                        if (page < resultado.TotalPages)
                            page++;
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Opción no válida.");
                        Console.ReadKey();
                        break;
                }
            }
            catch (HttpRequestException ex)
            {
                MainMenu.Header(currentUser);
                Console.WriteLine($"Error al consultar la API: {ex.Message}");
                Console.WriteLine("\nPulsa una tecla para volver.");
                Console.ReadKey();
                return;
            }
        }
    }

    //Filtrado
    public static async Task BuscarConFiltrosAsync(ProtectedApiClient apiClient, CurrentUser currentUser)
    {
        MainMenu.Header(currentUser);

        var filtros = SolicitarFiltros();

        await ConsultarPaginadoAsync(apiClient, currentUser, filtros);
    }

    private static NobelsFilter SolicitarFiltros()
    {
        var filtros = new NobelsFilter();

        Console.WriteLine("\n========== FILTROS DE BÚSQUEDA ==========");
        Console.WriteLine("Deja vacío cualquier campo que no quieras filtrar.");

        Console.Write("Año: ");
        var anyo = Console.ReadLine();

        if (int.TryParse(anyo, out int anyoValue))
            filtros.Anyo = anyoValue;

        Console.Write("Categoría: ");
        filtros.Categoria = LeerFiltro();

        Console.Write("País de nacimiento: ");
        filtros.PaisNacimiento = LeerFiltro();

        Console.Write("Nombre completo: ");
        filtros.Nombre = LeerFiltro();

        Console.Write("Sexo: ");
        filtros.Sexo = LeerFiltro();

        Console.Write("Premio: ");
        filtros.Premio = LeerFiltro();

        return filtros;
    }

    private static string? LeerFiltro()
    {
        var valor = Console.ReadLine()?.Trim();

        return string.IsNullOrWhiteSpace(valor)
            ? null
            : valor;
    }

    //Eliminar nobel
    public static async Task EliminarPorIdAsync(ProtectedApiClient apiClient, CurrentUser currentUser)
    {
        MainMenu.Header(currentUser);

        Console.WriteLine("========== ELIMINAR PREMIO NOBEL ==========");

        Console.Write("Introduce el ID del registro que quieres eliminar: ");

        if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
        {
            Console.WriteLine("El ID introducido no es válido.");
            Console.ReadKey();
            return;
        }

        Console.Write($"¿Confirmas que quieres eliminar el registro {id}? (S/N): ");

        var confirmacion = Console.ReadLine()?.Trim().ToUpperInvariant();

        if (confirmacion != "S")
        {
            Console.WriteLine("Operación cancelada.");
            Console.ReadKey();
            return;
        }

        try
        {
            using var response = await apiClient.DeleteNobelAsync(id);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"El registro {id} se ha eliminado correctamente.");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Console.WriteLine($"No existe ningún registro con el ID {id}.");
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"No se pudo eliminar el registro: {error}");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Error de comunicación con la API: {ex.Message}");
        }

        Console.WriteLine("\nPulsa una tecla para continuar...");
        Console.ReadKey();
    }

    //Actualizar un noble
    public static async Task ActualizarPorIdAsync(ProtectedApiClient apiClient, CurrentUser currentUser)
    {
        MainMenu.Header(currentUser);

        Console.WriteLine("========== ACTUALIZAR PREMIO NOBEL ==========");
        Console.Write("Introduce el ID del registro: ");

        if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
        {
            Console.WriteLine("ID no válido.");
            Console.ReadKey();
            return;
        }

        try
        {
            var nobel = await apiClient.GetNobelByIdAsync(id);

            if (nobel is null)
            {
                Console.WriteLine($"No existe ningún registro con el ID {id}.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nIntroduce los nuevos valores.");
            Console.WriteLine("ENTER conserva los campos obligatorios.");
            Console.WriteLine("ENTER deja vacíos los campos opcionales.\n");

            //TODO intentar usar reflection para hacer como en memoria.
            var cambios = new Dictionary<string, object?>
            {
                ["Anyo"] = LeerEnteroObligatorio("Año", nobel.Anyo),
                ["Categoria"] = LeerTextoObligatorio("Categoría", nobel.Categoria),
                ["Premio"] = LeerTextoObligatorio("Premio", nobel.Premio),
                ["Motivacion"] = LeerTextoOpcional("Motivación", nobel.Motivacion),
                ["PorcentajePremio"] = LeerTextoObligatorio("Porcentaje", nobel.PorcentajePremio),
                ["IdGalardonado"] = LeerEnteroObligatorio("ID Galardonado", nobel.IdGalardonado),
                ["TipoGalardonado"] = LeerTextoObligatorio("Tipo Galardonado", nobel.TipoGalardonado),
                ["NombreCompleto"] = LeerTextoObligatorio("Nombre completo", nobel.NombreCompleto),
                ["FechaNacimiento"] = LeerFechaOpcional("Fecha nacimiento", nobel.FechaNacimiento),
                ["CiudadNacimiento"] = LeerTextoOpcional("Ciudad nacimiento", nobel.CiudadNacimiento),
                ["PaisNacimiento"] = LeerTextoOpcional("País nacimiento", nobel.PaisNacimiento),
                ["Sexo"] = LeerTextoOpcional("Sexo", nobel.Sexo),
                ["NombreOrganizacion"] = LeerTextoOpcional("Organización", nobel.NombreOrganizacion),
                ["CiudadOrganizacion"] = LeerTextoOpcional("Ciudad organización", nobel.CiudadOrganizacion),
                ["PaisOrganizacion"] = LeerTextoOpcional("País organización", nobel.PaisOrganizacion),
                ["FechaMuerte"] = LeerFechaOpcional("Fecha muerte", nobel.FechaMuerte),
                ["CiudadMuerte"] = LeerTextoOpcional("Ciudad muerte", nobel.CiudadMuerte),
                ["PaisMuerte"] = LeerTextoOpcional("País muerte", nobel.PaisMuerte)
            };

            MainMenu.Header(currentUser);
            Console.WriteLine($"Se actualizará el registro {id}.");
            Console.Write("¿Confirmas los cambios? (S/N): ");

            if (Console.ReadLine()?.Trim().ToUpperInvariant() != "S")
            {
                Console.WriteLine("Actualización cancelada.");
                Console.ReadKey();
                return;
            }

            using var response = await apiClient.UpdateNobelAsync(id, cambios);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Registro actualizado correctamente.");
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error al actualizar: {error}");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Error de comunicación con la API: {ex.Message}");
        }
        catch (System.Text.Json.JsonException ex)
        {
            Console.WriteLine($"Error en los datos enviados: {ex.Message}");
        }

        Console.WriteLine("\nPulsa una tecla para continuar...");
        Console.ReadKey();
    }

    //Para texto que pueden ser nulas
    private static string? LeerTextoOpcional(string nombreCampo, string? valorActual)
    {
        Console.WriteLine($"{nombreCampo} (actual: {valorActual ?? "NULL"})");
        Console.Write("Nuevo valor (ENTER para dejar vacío): ");

        var entrada = Console.ReadLine()?.Trim();

        return string.IsNullOrWhiteSpace(entrada) ? null : entrada;
    }

    //Para testo obligatorio
    private static string? LeerTextoObligatorio(string nombreCampo, string valorActual)
    {
        Console.WriteLine($"{nombreCampo} (actual: {valorActual})");
        Console.Write("Nuevo valor (ENTER para conservar): ");

        var entrada = Console.ReadLine()?.Trim();

        return string.IsNullOrWhiteSpace(entrada) ? valorActual : entrada;
    }

    private static int LeerEnteroObligatorio(string nombreCampo, int valorActual)
    {
        while (true)
        {
            Console.WriteLine($"{nombreCampo} (actual: {valorActual})");
            Console.Write("Nuevo valor (ENTER para conservar): ");

            var entrada = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(entrada))
                return valorActual;

            if (int.TryParse(entrada, out int valor))
                return valor;

            Console.WriteLine("Introduce un número entero válido.");
        }
    }

    private static DateTime? LeerFechaOpcional(string nombreCampo, DateTime? valorActual)
    {
        Console.WriteLine($"{nombreCampo} (actual: {valorActual?.ToString("yyyy-MM-dd") ?? "NULL"})");

        Console.Write("Nueva fecha (yyyy-MM-dd, ENTER para dejar vacío): ");

        var entrada = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(entrada))
            return null;

        if (DateTime.TryParseExact(entrada, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out DateTime fecha))
        {
            return fecha;
        }

        Console.WriteLine("Fecha no válida. Utiliza el formato yyyy-MM-dd.");
        return LeerFechaOpcional(nombreCampo, valorActual);
    }

    private static Dictionary<string, object?> ObtenerCambios(Nobels nobel)
    {
        var cambios = new Dictionary<string, object?>();

        foreach (var propiedad in Nobels.ObtenerPropiedades())
        {
            if (propiedad.Name == nameof(Nobels.Id))
                continue;

            // Aquí recogeremos el nuevo valor según el tipo
            // de la propiedad.
        }

        return cambios;
    }

}
