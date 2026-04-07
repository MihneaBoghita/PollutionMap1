using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PollutionMap1.SqlDataAccess
{
    public class HartaRepository
    {
        private readonly string _connectionString;

        public HartaRepository()
        {
            _connectionString = DataAccess.GetConnectionString();
        }

        public void InsertIfNotExists(string nume, string fisier)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = @"IF NOT EXISTS(SELECT 1 FROM Harti WHERE NumeHarta = @nume)
                             INSERT INTO Harti (NumeHarta, FisierHarta)
                             VALUES (@nume, @fisier)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nume", nume);
                    cmd.Parameters.AddWithValue("@fisier", fisier);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
