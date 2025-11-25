using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonTutoCSharp._3.OrienteObjet
{
    internal class Constructeur
    {
        public string Name { get; set; }
        // ctor

        // oblige d'utiliser la methode pour instancier un objet
        public Constructeur(string name)
        {
            Name = name;
        }
    }
}
