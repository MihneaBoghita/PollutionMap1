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
    public partial class Vizualizare : Form
    {
        string con = Form1.con;
       
        float valMasuratoare;
        DateTime data;
        string data1;

        string numeHarta;
        
        bool green=false, yellow=false, red=false;

        List<Puncte> points = new List<Puncte>();
       List<Masurare> lista = new List<Masurare>();
        

        public Vizualizare()
        {
            InitializeComponent();
        }

        private void Vizualizare_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'poluareDataSet.Harti' table. You can move, or remove it, as needed.
            this.hartiTableAdapter.Fill(this.poluareDataSet.Harti);
        }

        void Harta()
        {

            if (comboBox_harti.SelectedIndex == 0)
            {
                pictureBox1.Image = Properties.Resources.harta_bucuresti;
                pictureBox2.Image = Properties.Resources.harta_bucuresti;
                numeHarta = "Harta Bucuresti";
            }
            if (comboBox_harti.SelectedIndex == 1)
            {
                pictureBox1.Image = Properties.Resources.harta_cluj;
                numeHarta = "Harta Cluj";
            }
            if (comboBox_harti.SelectedIndex == 2)
            {
                pictureBox1.Image = Properties.Resources.harta_constanta;
                pictureBox2.Image = Properties.Resources.harta_constanta;
                numeHarta = "Harta Constanta";
            }
            if (comboBox_harti.SelectedIndex == 3)
            {
                pictureBox1.Image = Properties.Resources.harta_iasi;
                pictureBox2.Image = Properties.Resources.harta_iasi;
                numeHarta = "Harta Iasi";
            }
            if (comboBox_harti.SelectedIndex == 4)
            {
                pictureBox1.Image = Properties.Resources.harta_sibiu;
                pictureBox2.Image = Properties.Resources.harta_sibiu;
                numeHarta = "Harta Sibiu";
            }
        }

        private void button_filtrare_Click(object sender, EventArgs e)
        {

            Harta();
            citire();
            pictureBox1.Invalidate();
            pictureBox2.Invalidate();
            data = DateTime.Parse(data1);
            dateTimePicker1.Value = data;
        }

        void citire()
        {

            lista.Clear();

            using (SqlConnection conn = new SqlConnection(con))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT PozitieX, PozitieY, ValoareMasurare,DataMasurare FROM Masurare WHERE IdHarta=@id", conn);

                cmd.Parameters.AddWithValue("@id", comboBox_harti.SelectedValue);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Masurare()
                    {
                        X = (int)reader["PozitieX"],
                        Y = (int)reader["PozitieY"],
                        Valoare = Convert.ToSingle(reader["ValoareMasurare"])
                    });
                   data1 =  reader["DataMasurare"].ToString();
                }
            }


        }

        private void button_resfiltru_Click(object sender, EventArgs e)
        {
            green = false;
            red = false;
            yellow = false;
            pictureBox1.Invalidate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

          
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            int x = e.X;
            int y = e.Y;

            addMasuratoare add = new addMasuratoare(x,y,numeHarta);
            this.Hide();
            add.ShowDialog();
            this.Close();
        }

        void rgb()
        {
            if (comboBox_filtru.SelectedIndex == 0)
            {
                green = true;
                yellow = true;
                red = true;

            }
            if (comboBox_filtru.SelectedIndex == 1 && green == false)
            { 
                green = true;
                yellow = false;
                red = false;

            }
            if (comboBox_filtru.SelectedIndex == 2 && yellow == false)
            {
                yellow = true;
                green = false;
                red = false;
            }
            if (comboBox_filtru.SelectedIndex == 3 && red == false)
            {
                red = true;
                green = false;
                yellow = false;
            }
        }
        
        private void pictureBox2_MouseClick(object sender, MouseEventArgs e)
        {
            points.Add(new Puncte()
            {
                x = e.X,
                y = e.Y
            });
            pictureBox2.Invalidate(); // IMPORTANT
        }

        private void pictureBox2_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen pen = new Pen(Color.Blue, 2);

            // desenează liniile
            for (int i = 0; i < points.Count - 1; i++)
            {
                Point p1 = new Point(points[i].x, points[i].y);
                Point p2 = new Point(points[i + 1].x, points[i + 1].y);

                g.DrawLine(pen, p1, p2);
            }
        }

        void desenare(PaintEventArgs e)
        {
            rgb();

            Graphics g = e.Graphics;
            Pen peng = new Pen(Color.Green);
            Pen penr = new Pen(Color.Red);
            Pen peny = new Pen(Color.Yellow);

            Brush brushg = new SolidBrush(Color.Green);
            Brush brushr = new SolidBrush(Color.Red);
            Brush brushy = new SolidBrush(Color.Yellow);

            Font font = new Font("Arial", 10);
            foreach (var m in lista)
            {
                    if (m.Valoare < 20 && green == true)
                    {
                        g.DrawEllipse(peng, m.X, m.Y, 20, 20);
                        g.DrawString(m.Valoare.ToString(), font, brushg, m.X + 3, m.Y + 3);
                    }
                    if (m.Valoare >= 20 && m.Valoare <= 40 && yellow == true)
                    {
                        g.DrawEllipse(peny, m.X, m.Y, 20, 20);
                        g.DrawString(m.Valoare.ToString(), font, brushy, m.X + 3, m.Y+3);
                    }
                    if (m.Valoare > 40 && red == true)
                    {
                        g.DrawEllipse(penr, m.X, m.Y, 20, 20);
                        g.DrawString(m.Valoare.ToString(), font, brushr, m.X + 3, m.Y+3);
                    }
                
            }

        }
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            desenare(e); // cercurile
            

        }
    }
}
