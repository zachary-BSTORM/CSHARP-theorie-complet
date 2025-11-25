using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonTutoCSharp.les_Tableaux
{
    public class lesTableauxUnidimensionnels
    {
        public void affichelesTableauxUnidimensionnels()
        {
            // tableaux accessible par sa position qui commence a 0 pour la premiere  position
            // et a longueur du tableau-1 pour la derniere position 

            //declaration d'un tableau de 5 elements de type int sans valeur a l'interieur
            int[] ints1 = new int[5];

            // declaration d'un tableau de 12 element de type string avec des valeurs a l'interieur
            string[] strings = 
            {
                "janvier",//0
                "fevrier",//1
                "mars",//2
                "avril",//3
                "mai",//4
                "juin",//5
                "juillet",//6
                "aout",//7
                "septembre",//8
                "octobre",//9
                "novembre",//10
                "decembre"//11
            };

            // On pourras parcourir le tableau grace a une boucle
            foreach (string s in strings) 
            {
                Console.WriteLine(s);
            }


            // taleaux de int de onze  elements allant de 0 a 10
            int[] ints = 
            {
                0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10
            };

            foreach (int i in ints) 
            {
                Console.WriteLine(i);
            }
        }
    }
}