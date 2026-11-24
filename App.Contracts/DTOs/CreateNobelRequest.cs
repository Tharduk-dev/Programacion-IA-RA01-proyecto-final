namespace App.Contracts.DTOs;

public class CreateNobelRequest
{
    public int Anyo { get; set; }
    public required string Categoria { get; set; }
    public required string Premio { get; set; }
    public string? Motivacion { get; set; }
    public required string PorcentajePremio { get; set; }
    public int IdGalardonado { get; set; }
    public required string TipoGalardonado { get; set; }
    public required string NombreCompleto { get; set; }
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