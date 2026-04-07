using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PollutionMap1.SqlDataAccess
{
    public static class DataAccess
    {
        public static string GetConnectionString()
        {
            string bdreal = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", ".."));
            AppDomain.CurrentDomain.SetData("DataDirectory", bdreal);

            return @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Poluare.mdf;Integrated Security=True";
        }
    }
}
