using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repositorio.Models
{
    public class NobelsFilter
    {
        //Definimos los filtros usables
        public int? Anio { get; set; }
        public string ? Categoria { get; set; }
        public string? Pais { get; set; }
        public string? Nombre { get; set; }
        public string? Sexo { get; set; }
        public string? Premio { get; set; }

    }
}
