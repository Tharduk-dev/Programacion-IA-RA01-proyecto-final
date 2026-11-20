using App.Repositorio.Models;
using Microsoft.VisualBasic.FileIO;
using System.Globalization;
using System.Text;

namespace App.Repositorio
{
    public class NobelsCsvLoader_deprecated
    {
        public static List<Nobels> LoadNovelsFromCsv(string csvFilePath)
        {
            var novels = new List<Nobels>();
            int id = 1;
            string? line;
            using var reader = new StreamReader(csvFilePath);
            reader.ReadLine();

            while ((line = reader.ReadLine()) != null)
            {
                string[] values = ParseCsvLine(line);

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
                    id: id
                );

                novels.Add(nobel);
                id++;
            }

            return novels;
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

        private static string[] ParseCsvLine(string line)
        {
            List<string> values = new List<string>();
            StringBuilder campo = new StringBuilder();
            bool dentroComillas = false;

            foreach (char caracter in line)
            {
                if (caracter == '"')
                {
                    dentroComillas = !dentroComillas;
                }
                else if (caracter == ',' && !dentroComillas)
                {
                    values.Add(campo.ToString());
                    campo.Clear();
                }
                else
                {
                    campo.Append(caracter);
                }
            }

            values.Add(campo.ToString());

            return values.ToArray();
        }
    }
}