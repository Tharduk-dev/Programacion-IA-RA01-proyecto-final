using App.Repositorio.Models;


namespace App.Repositorio.Interfaces
{
    public interface INobelsRepository
    {
        //TODO Definir todas las operaciones que vamos a usar
        List<Nobels> GetAll();
        Nobels? GetById(int id);
        void Insert(Nobels nobel);
        void Update(Nobels nobel);
        void Delete(int id);
    }
}
