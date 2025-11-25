using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonTutoCSharp
{
    public class LeSwitch
    {
        public void afficheLeSwitch() 
        {
            Console.WriteLine("entrez a , b ou c");
            string input = Console.ReadLine();

            // input sera la condition
            switch(input) 
            {
                // test de la condition
                case "a":
                    Console.WriteLine("vous avez entrez a");
                    break;
                // test de la condition
                case "b":
                    Console.WriteLine("vous avez entrez b");
                    break;
                // test de la condition
                case "c":
                    Console.WriteLine("vous avez  entrez c");
                    break;
                // action par defaut
                default:
                    Console.WriteLine("vous avez entrez autre chose");
                    break;
            }
        }
    }
}
