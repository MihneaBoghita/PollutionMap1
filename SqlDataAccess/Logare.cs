using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PollutionMap1.SqlDataAccess
{
    internal class Logare
    {       
        public static int UserCheck(string nume, string parola)
        {
            using (SqlConnection conn = new SqlConnection(DataAccess.GetConnectionString()))
            { 
                conn.Open();
                string query = "SELECT count(*) FROM Utilizatori WHERE @nume = NumeUtilizator AND @parola = Parola";
                using(SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@nume", nume);
                    cmd.Parameters.AddWithValue("@parola", parola);

                    int check = (int)cmd.ExecuteScalar();

                    return check;
                }
            }
        }
    }
}
