using App.Repositorio.Interfaces;
using App.Repositorio.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repositorio.Respositories
{
    public class NobelsDataBaseRepository : INobelsRepository
    {
        //Aqui hay que implementar la Configura MySQL, Code First y las migraciones además de Los CRUD de INobels
        // TODO Implementar las operaciones de Nobels que ya están hechas, Aquí.
        public List<Nobels> GetAll()
        {
            throw new NotImplementedException();
        }
        public Nobels? GetById(int id)
        {
            return Nobels.GetById(id);
        }
        public void Insert(Nobels nobel)
        {
            nobel.Insert();
        }
        public void Update(Nobels nobel)
        {
            nobel.Update();
        }
        public void Delete(int id)
        {
            Nobels.Delete(id);
        }
    }
}
