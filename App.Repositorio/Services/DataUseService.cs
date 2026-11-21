using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repositorio.Services
{
    public class DataUseService
    {
        private readonly IConfigurationRoot _configuration;

        public DataUseService(IConfigurationRoot configuration)
        {
            _configuration = configuration;
        }
        //Cambio de metodo en el uso de datos Memoria o DDBB
        public void SetStorageType(string storageType)
        {
            _configuration["DataUseConfig:StorageType"] = storageType;
            _configuration.Reload();
        }
    }
}
