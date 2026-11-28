
using App.Models.Models;
using Microsoft.VisualBasic.FileIO;
using System.Globalization;

namespace App.Repositorio
{
    public class NobelsCsvLoader
    {
        //Desde archivo
        public static List<Nobels> LoadNovelsFromCsv(string csvFilePath)
        {
            using TextFieldParser parser = new TextFieldParser(csvFilePath);
            return ParseNovels(parser);
        }
        //Desde Stream
        public static List<Nobels> LoadNovelsFromCsv(Stream csvStream)
        {
            using TextFieldParser parser = new TextFieldParser(csvStream);
            return ParseNovels(parser);
        }

        private static List<Nobels> ParseNovels(TextFieldParser parser)
        {
            var nobels = new List<Nobels>();

            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;

            int id = 1;
            parser.ReadFields();

            while (!parser.EndOfData)
            {
                string[] values = parser.ReadFields()!;

                var nobel = new Nobels(
                    int.Parse(values[0]),
                    values[1],
                    values[2],
                    NullIfEmpty(values[3]),
                    values[4],
                    int.Parse(values[5]),
                    values[6],
                    values[7],
                    ParseNullableDate(values[8]),
                    NullIfEmpty(values[9]),
                    NullIfEmpty(values[10]),
                    NullIfEmpty(values[11]),
                    NullIfEmpty(values[12]),
                    NullIfEmpty(values[13]),
                    NullIfEmpty(values[14]),
                    ParseNullableDate(values[15]),
                    NullIfEmpty(values[16]),
                    NullIfEmpty(values[17]),
                    id: id++
                );

                nobels.Add(nobel);
            }

            return nobels;
        }

        private static string? NullIfEmpty(string value)
        {
            if (string.IsNullOrWhiteSpace(value) ||
            value.Trim().Equals("NA", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return value.Trim();
        }

        private static DateTime? ParseNullableDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Equals("NA", StringComparison.OrdinalIgnoreCase))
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