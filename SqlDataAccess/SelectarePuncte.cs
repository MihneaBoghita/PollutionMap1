using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PollutionMap1.SqlDataAccess
{
    internal class SelectarePuncte
    {
        public static string Select(string numeHarta, List<Masurare> masuratori)
        {
            masuratori.Clear();
            string data1 = null;

            using (SqlConnection conn = new SqlConnection(DataAccess.GetConnectionString()))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT PozitieX, PozitieY, ValoareMasurare, DataMasurare FROM Masurare WHERE IdHarta=@id",
                    conn);

                cmd.Parameters.AddWithValue("@id", numeHarta);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    masuratori.Add(new Masurare()
                    {
                        X = (int)reader["PozitieX"],
                        Y = (int)reader["PozitieY"],
                        Valoare = Convert.ToSingle(reader["ValoareMasurare"])
                    });

                    data1 = reader["DataMasurare"].ToString();
                }
            }

            return data1;
        }
    }
}
