using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PollutionMap1.Model
{
    internal class SelectareHarta
    {
        public static void Selectare(PictureBox pb1, PictureBox pb2, int id,ref string numeHarta)
        {
            if (id == 0)
            {
                pb1.Image = Properties.Resources.harta_bucuresti;
                pb2.Image = Properties.Resources.harta_bucuresti;
                numeHarta = "Harta Bucuresti";
            }
            if (id == 1)
            {
                pb1.Image = Properties.Resources.harta_cluj;
                pb2.Image = Properties.Resources.harta_cluj;
                numeHarta = "Harta Cluj";
            }
            if (id == 2)
            {
                pb1.Image = Properties.Resources.harta_constanta;
                pb2.Image = Properties.Resources.harta_constanta;
                numeHarta = "Harta Constanta";
            }
            if (id == 3)
            {
                pb1.Image = Properties.Resources.harta_iasi;
                pb2.Image = Properties.Resources.harta_iasi;
                numeHarta = "Harta Iasi";
            }
            if (id== 4)
            {
                pb1.Image = Properties.Resources.harta_sibiu;
                pb2.Image = Properties.Resources.harta_sibiu;
                numeHarta = "Harta Sibiu";
            }
        }
    }
}
