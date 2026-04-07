using PollutionMap1.Model;
using PollutionMap1.SqlDataAccess;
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
        int X, Y;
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
          
          AdaugaMasuratoare.Add(numeHarta, X, Y,int.Parse(textBox1.Text));

            Vizualizare viz = new Vizualizare();
            this.Hide();
            viz.ShowDialog();
            this.Close();
        }
    }
}
