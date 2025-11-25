using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonTutoCSharp.Saise_au_Clavier
{
    public class SaisieAuClavier
    {
        public void afficherSaisieAuClavier()
        {
            Console.WriteLine("entrez un nombre");

            // recuperation d'un string ( texte )
            string input = Console.ReadLine();

            //recuperation d'un int ( nombre entier )
            int nombre = int.Parse(Console.ReadLine());

            //recuperation d'un double ( nombre a virgule )
            double nombreDouble = double.Parse(Console.ReadLine());
        }
    }
}
