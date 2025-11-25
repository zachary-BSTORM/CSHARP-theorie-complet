using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonTutoCSharp._3.OrienteObjet
{
    internal class Instanciation
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public void sePresenter(string name , string description)
        {
            Console.WriteLine("Je suis " + name + " et je suis " + description);
        }
    }


        // objet instancié
        // Instanciation instance = new Instanciation();

        // instance.Name = "Nom";
    
}
