using PollutionMap1.Model;
using PollutionMap1.SqlDataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PollutionMap1.Forms
{
    public partial class Inregistrare : Form
    {
        public Inregistrare()
        {
            InitializeComponent();
        }

        private void btn_Salvare_Click(object sender, EventArgs e)
        {
            string nume = txt_nume.Text;
            string parola = txt_parola.Text;
            string cparola = txt_cparola.Text;
            string email = txt_email.Text;
            if(CerinteUtilizator.Check(nume,parola,cparola,email) == false)
            {
                MessageBox.Show("Eroare!");
                return;
            }
            InregistrareCont.InCont(nume,parola,email);

            Vizualizare viz = new Vizualizare();
            this.Hide();
            viz.ShowDialog();
            this.Close();
        }

        private void btn_Renunta_Click(object sender, EventArgs e)
        {
            Autentificare aut = new Autentificare();
            this.Hide();
            aut.ShowDialog();
            this.Close();
        }
    }
}
