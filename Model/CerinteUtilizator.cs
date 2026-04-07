using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PollutionMap1.Model
{
    internal class CerinteUtilizator
    {
        public static bool Check(string nume, string parola, string cparola, string email)
        {
            if(nume.Length >= 4 && parola.Length >=6 && cparola == parola && email.EndsWith("@gmail.com"))
            {
                return true;
            }
            else
                return false;
        }
    }
}
