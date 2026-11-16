
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;

namespace App.Repositorio.Models
{
    // TODO Pensar en obtener menos datos de los que trae el csv
    public class Nobels
    {
        public int Id { get; set; } // ID UNICO IDENTIFICADOR DE FILAS
        public int Anio { get; set; } // year
        public string Categoria { get; set; } // category
        public string Premio { get; set; } // prize
        public string Motivacion { get; set; } // motivation
        public string PorcentajePremio { get; set; } // prize_share
        public int IdGalardonado { get; set; } // laureate_id
        public string TypeGalardonado { get; set; } // laureate_type
        public string NombreCompleto { get; set; } // full_name
        public DateTime FechaNacimiento { get; set; } // birth_date
        public string CiudadNacimiento { get; set; } // birth_city
        public string PaisNacimiento { get; set; } // birth_country
        public string Sexo { get; set; } // sex
        public string NombreOrganizacion { get; set; } // organization_name
        public string CiudadOrganizacion { get; set; } // organization_city
        public string PaisOrganizacion { get; set; } // organization_country
        public DateTime? FechaMuerte { get; set; } // death_date
        public string? CiudadMuerte { get; set; } // death_city
        public string? PaisMuerte { get; set; } // death_country

        public Nobels(int anio, string categoria, string premio, string motivacion, string porcentaje_premio, int id_galardonado, string type_galardonado, string nombre_completo, DateTime fecha_nacimiento, string ciudad_nacimiento, string pais_nacimiento, string sexo, string nombre_organizacion, string ciudad_organizacion, string pais_organizacion, DateTime fecha_muerte, string ciudad_muerte, string pais_muerte)
        {
            Anio = anio;
            Categoria = categoria;
            Premio = premio;
            Motivacion = motivacion;
            PorcentajePremio = porcentaje_premio;
            IdGalardonado = id_galardonado;
            TypeGalardonado = type_galardonado;
            NombreCompleto = nombre_completo;
            FechaNacimiento = fecha_nacimiento;
            CiudadNacimiento = ciudad_nacimiento;
            PaisNacimiento = pais_nacimiento;
            Sexo = sexo;
            NombreOrganizacion = nombre_organizacion;
            CiudadOrganizacion = ciudad_organizacion;
            PaisOrganizacion = pais_organizacion;
            FechaMuerte = fecha_muerte;
            CiudadMuerte = ciudad_muerte;
            PaisMuerte = pais_muerte;
        }

        public Nobels()
        {
            // Constructor vacío
        }

        public void DisplayNobelInfo()
        {
            Console.WriteLine($"Año: {Anio}");
            Console.WriteLine($"Categoría: {Categoria}");
            Console.WriteLine($"Premio: {Premio}");
            Console.WriteLine($"Motivación: {Motivacion}");
            Console.WriteLine($"Porcentaje del premio: {PorcentajePremio}");
            Console.WriteLine($"ID del galardonado: {IdGalardonado}");
            Console.WriteLine($"Tipo de galardonado: {TypeGalardonado}");
            Console.WriteLine($"Nombre completo: {NombreCompleto}");
            Console.WriteLine($"Fecha de nacimiento: {FechaNacimiento.ToShortDateString()}");
            Console.WriteLine($"Ciudad de nacimiento: {CiudadNacimiento}");
            Console.WriteLine($"País de nacimiento: {PaisNacimiento}");
            Console.WriteLine($"Sexo: {Sexo}");
            Console.WriteLine($"Nombre de la organización: {NombreOrganizacion}");
            Console.WriteLine($"Ciudad de la organización: {CiudadOrganizacion}");
            Console.WriteLine($"País de la organización: {PaisOrganizacion}");
            Console.WriteLine($"Fecha de muerte: {FechaMuerte?.ToShortDateString()}");
            Console.WriteLine($"Ciudad de muerte: {CiudadMuerte}");
            Console.WriteLine($"País de muerte: {PaisMuerte}");
        }
    }
}