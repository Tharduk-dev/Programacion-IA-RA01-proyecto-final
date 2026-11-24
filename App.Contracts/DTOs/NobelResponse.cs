namespace App.Contracts.DTOs;

public class NobelResponse
{
    public int Id { get; set; }
    public int Anyo { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string Premio { get; set; } = string.Empty;
    public string? Motivacion { get; set; }
    public string PorcentajePremio { get; set; } = string.Empty;
    public int IdGalardonado { get; set; }
    public string TipoGalardonado { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public DateTime? FechaNacimiento { get; set; }
    public string? CiudadNacimiento { get; set; }
    public string? PaisNacimiento { get; set; }
    public string? Sexo { get; set; }
    public string? NombreOrganizacion { get; set; }
    public string? CiudadOrganizacion { get; set; }
    public string? PaisOrganizacion { get; set; }
    public DateTime? FechaMuerte { get; set; }
    public string? CiudadMuerte { get; set; }
    public string? PaisMuerte { get; set; }
}