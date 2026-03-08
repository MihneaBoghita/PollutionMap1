using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PollutionMap1
{
    public partial class Form1 : Form
    {
      public static string con = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Poluare.mdf;Integrated Security=True";
        string path_harti = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resurse", "harti.txt");
        string path_masurari = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resurse", "masurari.txt");
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string bdreal = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", ".."));
            AppDomain.CurrentDomain.SetData("DataDirectory",bdreal);

            citire1();
            citire2();
        }

        void citire1()
        {
            string[] linii = File.ReadAllLines(path_harti);
            foreach (string line in linii)
            {
                string[] m = line.Split('#');
                string nume = m[0];
                string fisier = m[1];

                using (SqlConnection conn = new SqlConnection(con))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("IF NOT EXISTS(SELECT 1 from Harti WHERE NumeHarta = @nume) BEGIN " +
                        "INSERT INTO Harti (NumeHarta,FisierHarta) VALUES (@nume,@fisier) end", conn))
                    { 
                        cmd.Parameters.AddWithValue("@nume",nume);
                        cmd.Parameters.AddWithValue("@fisier", fisier);

                        cmd.ExecuteNonQuery();
                    }

                }
            }
        }
        void citire2()
        {
            string[] linii = File.ReadAllLines(path_masurari);
            foreach (string line in linii)
            {
                string[] m = line.Split('#');
                string id = m[0];
                int x= int.Parse(m[1]);
                int y = int.Parse(m[2]);
                float val = float.Parse(m[3]);
                DateTime data = DateTime.ParseExact(m[4], "dd/MM/yyyy HH:mm", null);

                using (SqlConnection conn = new SqlConnection(con))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("IF NOT EXISTS(SELECT 1 from Masurare WHERE IdHarta = @id) BEGIN " +
                        "INSERT INTO Masurare (IdHarta,PozitieX,PozitieY,ValoareMasurare,DataMasurare) VALUES (@id,@X,@Y,@val,@data) end", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@X", x);
                        cmd.Parameters.AddWithValue("@Y", y);
                        cmd.Parameters.AddWithValue("@val", val);
                        cmd.Parameters.AddWithValue("@data", data);

                        cmd.ExecuteNonQuery();
                    }

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Vizualizare viz = new Vizualizare();
            this.Hide();
            viz.ShowDialog();
            this.Close();
        }
    }
}
