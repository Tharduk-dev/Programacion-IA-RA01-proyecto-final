using System;
using System.Collections.Generic;
using System.Text;
using App.Repositorio.Models;

namespace App.Repositorio
{
    public class NovelsCsvLoader
    {
        public static List<Nobels> LoadNovelsFromCsv(string csvFilePath)
        {
            var novels = new List<Nobels>();
            using (var reader = new StreamReader(csvFilePath))
            {
                // Skip the header line
                reader.ReadLine();
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var values = line.Split(',');
                    // Assuming the CSV columns are in the same order as the Nobels constructor parameters
                    var novel = new Nobels(
                        int.Parse(values[0]), // Anio
                        values[1],            // Categoria
                        values[2],            // Premio
                        values[3],            // Motivacion
                        values[4],            // PorcentajePremio
                        int.Parse(values[5]), // IdGalardonado
                        values[6],            // TypeGalardonado
                        values[7],            // NombreCompleto
                        DateTime.Parse(values[8]), // FechaNacimiento
                        values[9],            // CiudadNacimiento
                        values[10],           // PaisNacimiento
                        values[11],           // Sexo
                        values[12],           // NombreOrganizacion
                        values[13],           // CiudadOrganizacion
                        values[14],           // PaisOrganizacion
                        string.IsNullOrEmpty(values[15]) ? (DateTime?)null : DateTime.Parse(values[15]), // FechaMuerte (nullable)
                        string.IsNullOrEmpty(values[16]) ? null : values[16], // CiudadMuerte (nullable)
                        string.IsNullOrEmpty(values[17]) ? null : values[17]  // PaisMuerte (nullable)
                    );
                    novels.Add(novel);
                }
            }
            return novels;
        }
    }
}
