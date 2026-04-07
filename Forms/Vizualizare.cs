using PollutionMap1.Model;
using PollutionMap1.SqlDataAccess;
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
        DateTime data;
        string data1;

        string numeHarta;
        
        bool green=false, yellow=false, red=false;

        List<Puncte> points = new List<Puncte>();
       List<Masurare> masuratori = new List<Masurare>();
        

        public Vizualizare()
        {
            InitializeComponent();
        }

        private void Vizualizare_Load(object sender, EventArgs e)
        {
            this.hartiTableAdapter.Fill(this.poluareDataSet.Harti);
        }

        private void button_filtrare_Click(object sender, EventArgs e)
        {
            SelectareHarta.Selectare(pictureBox1, pictureBox2, comboBox_harti.SelectedIndex,ref numeHarta);
            data1 = SelectarePuncte.Select(comboBox_harti.SelectedValue.ToString(), masuratori);
            pictureBox1.Invalidate();
            pictureBox2.Invalidate();
            data = DateTime.Parse(data1);
            dateTimePicker1.Value = data;
        }

        private void button_resfiltru_Click(object sender, EventArgs e)
        {
            green = false;
            red = false;
            yellow = false;
            pictureBox1.Invalidate();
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
        
        private void pictureBox2_MouseClick(object sender, MouseEventArgs e)
        {
            points.Add(new Puncte()
            {
                x = e.X,
                y = e.Y
            });
            pictureBox2.Invalidate();
        }

        private void pictureBox2_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen pen = new Pen(Color.Blue, 2);

            for (int i = 0; i < points.Count - 1; i++)
            {
                Point p1 = new Point(points[i].x, points[i].y);
                Point p2 = new Point(points[i + 1].x, points[i + 1].y);

                g.DrawLine(pen, p1, p2);
            }
        }
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            SelectareCulori.Select(ref green, ref yellow, ref red, comboBox_filtru.SelectedIndex);
            DesenarePuncte.Desenare(e, masuratori, green, yellow, red);
        }
    }
}
