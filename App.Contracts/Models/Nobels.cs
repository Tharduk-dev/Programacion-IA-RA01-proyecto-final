using System.ComponentModel.DataAnnotations;
using System.Reflection;
namespace App.Models.Models;

// TODO Pensar en obtener menos datos de los que trae el csv
public class Nobels
{
    public int Id { get; set; } // ID UNICO IDENTIFICADOR DE FILAS
    public int Anyo { get; set; } // year
    [MaxLength(20)]
    public string Categoria { get; set; } // category
    [MaxLength(100)]
    public string Premio { get; set; } // prize
    public string? Motivacion { get; set; } // motivation
    [MaxLength(10)]
    public string PorcentajePremio { get; set; } // prize_share
    public int IdGalardonado { get; set; } // laureate_id
    [MaxLength(20)]
    public string TipoGalardonado { get; set; } // laureate_type
    [MaxLength(200)]
    public string NombreCompleto { get; set; } // full_name
    public DateTime? FechaNacimiento { get; set; } // birth_date
    [MaxLength(100)]
    public string? CiudadNacimiento { get; set; } // birth_city
    [MaxLength(100)]
    public string? PaisNacimiento { get; set; } // birth_country
    [MaxLength(10)]
    public string? Sexo { get; set; } // sex
    [MaxLength(200)]
    public string? NombreOrganizacion { get; set; } // organization_name
    [MaxLength(100)]
    public string? CiudadOrganizacion { get; set; } // organization_city
    [MaxLength(100)]
    public string? PaisOrganizacion { get; set; } // organization_country
    public DateTime? FechaMuerte { get; set; } // death_date
    [MaxLength(100)]
    public string? CiudadMuerte { get; set; } // death_city
    [MaxLength(100)]
    public string? PaisMuerte { get; set; } // death_country

    public Nobels(int anyo, string categoria, string premio, string? motivacion, string porcentaje_premio, int id_galardonado, string type_galardonado, string nombre_completo, DateTime? fecha_nacimiento, string? ciudad_nacimiento, string? pais_nacimiento, string? sexo, string? nombre_organizacion, string? ciudad_organizacion, string? pais_organizacion, DateTime? fecha_muerte, string? ciudad_muerte, string? pais_muerte, int id = 0)
    {
        Id = id;
        Anyo = anyo;
        Categoria = categoria;
        Premio = premio;
        Motivacion = motivacion;
        PorcentajePremio = porcentaje_premio;
        IdGalardonado = id_galardonado;
        TipoGalardonado = type_galardonado;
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

    /// <summary>
    /// Obtiene todas las propiedades de nobel
    /// </summary>
    /// <returns>Listado de Propiedades</returns>
    public static PropertyInfo[] ObtenerPropiedades()
    {
        //return [.. typeof(Nobels).GetProperties().Select(p => p.Name)];
        return typeof(Nobels).GetProperties();
    }

}