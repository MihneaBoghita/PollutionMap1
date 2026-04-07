using PollutionMap1.SqlDataAccess;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PollutionMap1.Model
{
    public static class CitireBD
    {
        public static void citire()
        {
            string path_harti = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resurse", "harti.txt");
            string path_masurari = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resurse", "masurari.txt");

            var hartaRepo = new HartaRepository();
            var masurareRepo = new MasurareRepository();

            foreach (var line in File.ReadAllLines(path_harti))
            {
                string[] parts = line.Split('#');
                hartaRepo.InsertIfNotExists(parts[0], parts[1]);
            }

            foreach (var line in File.ReadAllLines(path_masurari))
            {
                string[] parts = line.Split('#');

                try
                {
                    string id = parts[0];
                    int x = int.Parse(parts[1].Trim());
                    int y = int.Parse(parts[2].Trim());
                    float val = float.Parse(parts[3].Trim());
                    DateTime data = DateTime.ParseExact(parts[4].Trim(), "dd/MM/yyyy HH:mm",null);

                    masurareRepo.InsertMasurare(id, x, y, val, data);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Eroare la linia: " + string.Join("#", parts));
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
