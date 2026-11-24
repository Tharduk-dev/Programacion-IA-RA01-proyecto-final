namespace App.Contracts.DTOs;

public class NobelFilterRequest
{
    public int? Anyo { get; set; }
    public string? Categoria { get; set; }
    public string? PaisNacimiento { get; set; }
    public string? Nombre { get; set; }
    public string? Sexo { get; set; }
    public string? Premio { get; set; }
}