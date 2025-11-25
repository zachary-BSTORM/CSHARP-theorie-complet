using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonTutoCSharp
{
    public class modificationValeurs
    {
        public void affichermodificationValeurs()
        {
            Console.WriteLine(" + - / * % ++ -- += -= ");

            int a = 1;
            int b =2;

            int c = a + b;

            c = a - b;

            c = a / b;

            c = a * b;

            c = a % b;

            int compteur = 0;
            Console.WriteLine(compteur);

            compteur++;
            compteur += 1;
            Console.WriteLine(compteur);

            
            ++compteur; 
            Console.WriteLine(compteur);

            compteur--;

            compteur -= 1;

        }
    }
}
