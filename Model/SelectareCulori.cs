using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PollutionMap1.Model
{
    internal class SelectareCulori
    {
        public static void Select(ref bool green,ref bool yellow,ref bool red, int id)
        {
            if (id == 0)
            {
                green = true;
                yellow = true;
                red = true;

            }
            if (id == 1 && green == false)
            {
                green = true;
                yellow = false;
                red = false;

            }
            if (id == 2 && yellow == false)
            {
                yellow = true;
                green = false;
                red = false;
            }
            if (id == 3 && red == false)
            {
                red = true;
                green = false;
                yellow = false;
            }
        }
    }
}
