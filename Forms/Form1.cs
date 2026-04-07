using PollutionMap1.Forms;
using PollutionMap1.Model;
using PollutionMap1.SqlDataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PollutionMap1
{
    public partial class Autentificare : Form
    {
       
        
        public Autentificare()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CitireBD.citire();
        }
        private void btn_logare_Click(object sender, EventArgs e)
        {
            string nume = txt_Nume.Text;
            string parola = txt_parola.Text;

            int check = Logare.UserCheck(nume,parola);
            if (check == 1)
            {
                Vizualizare viz = new Vizualizare();
                this.Hide();
                viz.ShowDialog();
                this.Close();
            }
        }
        private void btn_ContNou_Click(object sender, EventArgs e)
        {
            Inregistrare inr = new Inregistrare();
            this.Hide();
            inr.ShowDialog();
            this.Close();
        }
    }
}
