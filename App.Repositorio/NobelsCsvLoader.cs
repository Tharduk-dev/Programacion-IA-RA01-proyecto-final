
using App.Repositorio.Models;
using Microsoft.VisualBasic.FileIO;
using System.Globalization;

namespace App.Repositorio
{
    public class NobelsCsvLoader
    {
        public static List<Nobels> LoadNovelsFromCsv(string csvFilePath)
        {
            var nobels = new List<Nobels>();
            using TextFieldParser parser = new TextFieldParser(csvFilePath);

            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;
            int id = 1;
            // Saltar encabezado
            parser.ReadFields();

            while (!parser.EndOfData)
            {
                string[] values = parser.ReadFields()!;

                var nobel = new Nobels(
                    int.Parse(values[0]),                   // Anio
                    values[1],                              // Categoria
                    values[2],                              // Premio
                    values[3],                              // Motivacion
                    values[4],                              // PorcentajePremio
                    int.Parse(values[5]),                   // IdGalardonado
                    values[6],                              // TipoGalardonado
                    values[7],                              // NombreCompleto
                    ParseNullableDate(values[8]),            // FechaNacimiento
                    NullIfEmpty(values[9]),                  // CiudadNacimiento
                    NullIfEmpty(values[10]),                 // PaisNacimiento
                    NullIfEmpty(values[11]),                 // Sexo
                    NullIfEmpty(values[12]),                 // NombreOrganizacion
                    NullIfEmpty(values[13]),                 // CiudadOrganizacion
                    NullIfEmpty(values[14]),                 // PaisOrganizacion
                    ParseNullableDate(values[15]),           // FechaMuerte
                    NullIfEmpty(values[16]),                 // CiudadMuerte
                    NullIfEmpty(values[17]),                  // PaisMuerte
                    id:id
                );

                nobels.Add(nobel);
                id++;

            }
            return nobels;
        }

        private static string? NullIfEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        private static DateTime? ParseNullableDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            if (DateTime.TryParse(
                value,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date))
            {
                return date;
            }

            return null;
        }
    }
}