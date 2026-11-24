using System.Reflection;
using System.Text.Json;
using App.Repositorio.Models;
using App.Contracts.DTOs;

namespace App.api.Mappers;

public class ObjectMapper
{
    public static TDestino Mapear<TOrigen, TDestino>(TOrigen origen,params string[] excluir) where TDestino : new()
    {
        var destino = new TDestino();
        foreach (var propiedad in typeof(TDestino).GetProperties())
        {
            if (!propiedad.CanWrite || excluir.Contains(propiedad.Name))
                continue;

            var propiedadOrigen = typeof(TOrigen)
                .GetProperty(propiedad.Name);

            if (propiedadOrigen is not null &&
                propiedadOrigen.CanRead &&
                propiedad.PropertyType == propiedadOrigen.PropertyType)
            {
                propiedad.SetValue(
                    destino,
                    propiedadOrigen.GetValue(origen));
            }
        }

        return destino;
    }
    
    public static Nobels ActualizarNobel(JsonElement json, Nobels nobel)
    {
        if (json.ValueKind != JsonValueKind.Object)
            throw new JsonException("Se esperaba un objeto JSON.");

        var opciones = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var nullability = new NullabilityInfoContext(); // Permite consultar si una propiedad admite valores nulos

        var cambios = new List<(PropertyInfo Propiedad, object? Valor)>();  // tuplas Clave:valor

        foreach (var campo in json.EnumerateObject())
        {
            var propiedad = typeof(Nobels).GetProperty(
                campo.Name,
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.IgnoreCase);
            
            if (propiedad is null)
                throw new JsonException($"La propiedad '{campo.Name}' no existe.");
            if (!propiedad.CanWrite)
                throw new JsonException($"La propiedad '{campo.Name}' no se puede actualizar.");
            if (propiedad.Name == nameof(Nobels.Id))
                throw new JsonException($"La propiedad '{campo.Name}' no se puede actualizar.");
            if (typeof(CreateNobelRequest).GetProperty(propiedad.Name) is null)
                throw new JsonException($"La propiedad '{campo.Name}' no existe.");

            var valor = campo.Value.Deserialize(propiedad.PropertyType, opciones);
            if (valor is null && nullability.Create(propiedad).WriteState == NullabilityState.NotNull)
            {
                throw new JsonException($"La propiedad '{campo.Name}' no admite null.");
            }

            cambios.Add((propiedad, valor));
        }

        foreach (var cambio in cambios)
            cambio.Propiedad.SetValue(nobel, cambio.Valor);

        return nobel;
    }
}