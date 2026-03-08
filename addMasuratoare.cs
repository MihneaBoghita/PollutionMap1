using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PollutionMap1
{
    public partial class addMasuratoare : Form
    {
        string con = Form1.con;
        int X, Y;
        DateTime data = DateTime.Now;
        string numeHarta;
        public addMasuratoare(int x, int y, string nume)
        {
            InitializeComponent();
            X = x;
            Y = y;
            numeHarta = nume; 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(con))
            { 
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("IF NOT EXISTS (SELECT 1  FROM Masurare WHERE PozitieX = @x and IdHarta = @id)" +
                    "BEGIN INSERT INTO Masurare (IdHarta,PozitieX,PozitieY,ValoareMasurare,DataMasurare) VALUES (@id,@X,@Y,@val,@data) end",conn))
                { 
                    cmd.Parameters.AddWithValue("@id",numeHarta);
                    cmd.Parameters.AddWithValue("@X", X);
                    cmd.Parameters.AddWithValue("@Y", Y);
                    cmd.Parameters.AddWithValue("@val", int.Parse(textBox1.Text));
                    cmd.Parameters.AddWithValue("@data", data);

                    cmd.ExecuteNonQuery();

                }
            }
            Vizualizare viz = new Vizualizare();
            this.Hide();
            viz.ShowDialog();
            this.Close();
        }
    }
}
