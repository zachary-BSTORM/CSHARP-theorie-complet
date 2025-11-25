using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonTutoCSharp.les_Structures_Conditionnelles
{
    public class StructuresConditionnelles
    {
        public void afficheStructuresConditionnelles()
        {
            // condition : compteur(i) sera incrémenter jusqu'a une condition de sortie (i<10)
            // tant que la condition de sortie n'est pas rempli on incremente i (i++)
            for (int i = 0; i < 10; i++) 
            {
                Console.WriteLine("la valeur de i " + i);

            }

            int j = 0;
            //tant que conditions ( j < 3 ) est rempli on execute le code
            while (j < 3) 
            {
                Console.WriteLine("faire quelque chose");
                j++;
            }

            string[] strings = { "un", "deux", "trois" };
            foreach (string s in strings)
            {
                Console.WriteLine(s);
            }
        }
    }
}
