using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonTutoCSharp._3.OrienteObjet
{
    public class BlocAccesVariables
    {
        public void accesVariables()
        {
            // la variable ne sera accessible que dans la methode
            string partout = "partout";
        }

        string partout = "partout";
        public void afficheBlocAccesVariables()
        {
            Console.WriteLine(this.partout);
        }

        public int RenvoieUneValeur(int nombre1, int nombre2)
        {
            int nombre = nombre1 + nombre2;
            return nombre;
        }
    }
}
