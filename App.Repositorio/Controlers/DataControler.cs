using App.Repositorio.Configuration;
using App.Repositorio.Interfaces;
using App.Repositorio.Models;
using App.Repositorio.Respositories;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repositorio.Controlers
{
    public class DataControler
    {
        private readonly IOptionsMonitor<DataUseConfig> _options;
        private readonly NobelsMemoryRepository _memory;
        private readonly NobelsDataBaseRepository _database;
        //Según la configuracion activa usamos Memoria o Mysql a traves del interfaz
        private INobelsRepository Repository =>
            _options.CurrentValue.StorageType == "MySQL"
            ? _database
            : _memory;

        public DataControler(IOptionsMonitor<DataUseConfig> options,
            NobelsMemoryRepository memory,
            NobelsDataBaseRepository database)
        {
            _options = options;
            _memory = memory;
            _database = database;
        }

        public List<Nobels> GetAll()
        {
            return Repository.GetAll();
        }

        public Nobels? GetById(int id)
        {
            return Repository.GetById(id);
        }
        public void Insert(Nobels nobel)
        {
            Repository.Insert(nobel);
        }
        public void Update(Nobels nobel)
        {
            Repository.Update(nobel);
        }
        public void Delete(int id)
        {
            Repository.Delete(id);
        }
            
    }
}
