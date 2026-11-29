using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace App.Repositorio.Services
{
    public class DataUseService
    {
        private readonly IConfigurationRoot _configuration;
        private readonly string _settingsPath;

        public DataUseService(IConfigurationRoot configuration)
        {
            _configuration = configuration;
            //Trabajaremos con appsetings.json
            string currentDirectory = Directory.GetCurrentDirectory();
            string configDirectory = File.Exists(Path.Combine(currentDirectory, "appsettings.json")) ? currentDirectory: AppContext.BaseDirectory;
            _settingsPath = Path.Combine(configDirectory, "appsettings.json");
        }


        // Consultar el sistema de almacenamiento actual
        public string GetStorageType()
        {
            return _configuration["DataUseConfig:StorageType"] ?? "Memory";
        }

        //Cambio de metodo en el uso de datos Memoria o DDBB y guardar el metodo
        public void SetStorageType(string storageType)
        {
            if (storageType != "Memory" && storageType != "MySql")
                throw new ArgumentException("Tipo de almacenamiento no válido.");

            if (!File.Exists(_settingsPath))
                throw new FileNotFoundException(
                    "No se encuentra appsettings.json",
                    _settingsPath);

            // Leer la configuración existente
            var json = File.ReadAllText(_settingsPath);

            using var document = JsonDocument.Parse(json);

            var configuration = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)
                ?? new Dictionary<string, JsonElement>();

            // Actualizar únicamente DataUseConfig
            var updatedConfiguration = new Dictionary<string, object>();

            foreach (var section in configuration)
            {
                if (section.Key != "DataUseConfig")
                    updatedConfiguration[section.Key] = section.Value;
            }

            updatedConfiguration["DataUseConfig"] = new
            {
                StorageType = storageType
            };

            // Guardar el archivo
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            File.WriteAllText(
                _settingsPath,
                JsonSerializer.Serialize(updatedConfiguration, options));

            // Recargar la configuración activa
            _configuration.Reload();
        }
    }
}
