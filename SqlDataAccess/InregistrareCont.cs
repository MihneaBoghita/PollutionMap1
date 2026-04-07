using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PollutionMap1.SqlDataAccess
{
    internal class InregistrareCont
    {
       public static void InCont(string nume, string parola, string email)
       {
            using (SqlConnection conn = new SqlConnection(DataAccess.GetConnectionString()))
            { 
                conn.Open();

                string query = "INSERT INTO Utilizatori (NumeUtilizator,Parola,EmailUtilizator,UltimaUtilizare) " +
                    "VALUES (@nume,@parola,@email,@ultimaUtilizare)";

                using (SqlCommand cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@nume", nume);
                    cmd.Parameters.AddWithValue("@parola", parola);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@ultimaUtilizare",DateTime.Now);

                    cmd.ExecuteNonQuery();
                }
            }
       }
    }
}
