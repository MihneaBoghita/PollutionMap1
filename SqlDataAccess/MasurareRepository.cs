using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PollutionMap1.SqlDataAccess
{
    public class MasurareRepository
    {
        private readonly string _connectionString;

        public MasurareRepository()
        {
            _connectionString = DataAccess.GetConnectionString();
        }

        public void InsertMasurare(string id, int x, int y, float val, DateTime data)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = @"IF NOT EXISTS(SELECT 1 FROM Masurare WHERE PozitieX = @x AND PozitieY = @y) BEGIN INSERT INTO Masurare 
            (IdHarta, PozitieX, PozitieY, ValoareMasurare, DataMasurare)
            VALUES (@id, @x, @y, @val, @data) END";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@x", x) ;
                    cmd.Parameters.AddWithValue("@y", y);
                    cmd.Parameters.AddWithValue("@val", val);
                    cmd.Parameters.AddWithValue("@data", data);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
