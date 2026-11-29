using App.Models.Models;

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

        //Filtrado por año, categoria, premio, pais, nombre, sexo
        List<Nobels> Search(NobelsFilter filters);

        //Implementamos metodo para la paginación
        List<Nobels> GetPaged(NobelsFilter? filters, int page, int pageSize, out int totalRecords);
    }
}
