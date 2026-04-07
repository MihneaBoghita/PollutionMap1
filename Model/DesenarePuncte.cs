using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PollutionMap1.Model
{
    internal class DesenarePuncte
    {
        public static void Desenare(PaintEventArgs e, List<Masurare> masuratori, bool green, bool yellow, bool red)
        {

            Graphics g = e.Graphics;
            Pen peng = new Pen(Color.Green);
            Pen penr = new Pen(Color.Red);
            Pen peny = new Pen(Color.Yellow);

            Brush brushg = new SolidBrush(Color.Green);
            Brush brushr = new SolidBrush(Color.Red);
            Brush brushy = new SolidBrush(Color.Yellow);

            Font font = new Font("Arial", 10);
            foreach (var m in masuratori)
            {
                if (m.Valoare < 20 && green == true)
                {
                    g.DrawEllipse(peng, m.X, m.Y, 20, 20);
                    g.DrawString(m.Valoare.ToString(), font, brushg, m.X + 3, m.Y + 3);
                }
                if (m.Valoare >= 20 && m.Valoare <= 40 && yellow == true)
                {
                    g.DrawEllipse(peny, m.X, m.Y, 20, 20);
                    g.DrawString(m.Valoare.ToString(), font, brushy, m.X + 3, m.Y + 3);
                }
                if (m.Valoare > 40 && red == true)
                {
                    g.DrawEllipse(penr, m.X, m.Y, 20, 20);
                    g.DrawString(m.Valoare.ToString(), font, brushr, m.X + 3, m.Y + 3);
                }

            }
        }
    }
}
