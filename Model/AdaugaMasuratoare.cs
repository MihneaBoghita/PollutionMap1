using PollutionMap1.SqlDataAccess;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PollutionMap1.Model
{
    internal class AdaugaMasuratoare
    {
        public static void Add(string numeHarta, int X, int Y, int val)
        {
            using (SqlConnection conn = new SqlConnection(DataAccess.GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"
                    IF NOT EXISTS (
                        SELECT 1 
                        FROM Masurare 
                        WHERE PozitieX = @X AND IdHarta = @id
                    )
                    BEGIN 
                        INSERT INTO Masurare 
                        (IdHarta, PozitieX, PozitieY, ValoareMasurare, DataMasurare) 
                        VALUES (@id, @X, @Y, @val, @data) 
                     END", conn))
                {
                    cmd.Parameters.AddWithValue("@id", numeHarta);
                    cmd.Parameters.AddWithValue("@X", X);
                    cmd.Parameters.AddWithValue("@Y", Y);
                    cmd.Parameters.AddWithValue("@val", val);
                    cmd.Parameters.AddWithValue("@data", DateTime.Now);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
