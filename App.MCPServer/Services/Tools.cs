using App.Repositorio.Controllers;
using App.Models.Models;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace App.MCPServer.Services
{
    [McpServerToolType]
    public class Tools(DataController dataController)
    {
        private readonly DataController _dataController = dataController;

        [McpServerTool, Description("Devuelve todos los premios Nobel con todos sus datos")]
        public List<Nobels> GetAll()
        {
            return _dataController.GetAll();
        }

        [McpServerTool, Description("Obtiene un premio Nobel por su identificador")]
        public Nobels GetById(int id)
        {
            var nobel = _dataController.GetById(id);
            return nobel;
        }

        [McpServerTool, Description("Busca premios Nobel utilizando filtros")]
        public List<Nobels> Search(NobelsFilter filters)
        {
            return _dataController.Search(filters);
        }

        [McpServerTool, Description("Inserta un nuevo premio Nobel")]
        public string Insert(Nobels nobel)
        {
            _dataController.Insert(nobel);
            return "Premio Nobel insertado correctamente.";
        }

        [McpServerTool, Description("Elimina un premio Nobel por su identificador")]
        public string Delete(int id)
        {
            _dataController.Delete(id);
            return $"Premio Nobel {id} eliminado.";
        }
    }
}
