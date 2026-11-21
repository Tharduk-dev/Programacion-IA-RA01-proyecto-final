using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repositorio.Models
{
    public class NobelsFilter
    {
        //Definimos los filtros usables
        public int? Anyo { get; set; }
        public string ? Categoria { get; set; }
        public string? PaisNacimiento { get; set; }
        public string? Nombre { get; set; }
        public string? Sexo { get; set; }
        public string? Premio { get; set; }

    }
}