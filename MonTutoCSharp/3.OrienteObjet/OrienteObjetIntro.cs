using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonTutoCSharp.OrienteObjet
{
    public class OrienteObjetintro
    {

        //public accessible partout
        //protected heritage accessible dans la classe et les classe enfant uniquement
        //private accessible dans la classe uniquement
        //internal accessible dans le meme projet uniquement

        //Definition d'un objet


        private int _id { get; set; }
        private string _name { get; set; }
        private string _description { get; set; }

        public int Id 
        { 
            get { return _id; }
            set { _id = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Description 
        { 
            get { return _description; }
            set { _description = value; }
        }

        //constructeur par defaut oblige l'insertion de certaines données a l'instanciation de l'objet
        public OrienteObjetintro(int Id,string Name,string Description)
        {
            _id = Id;
            _name = Name;
            _description = Description;
        }

        //instanciation 
        
        //Orienteobjetintro objet = new OrienteObjet();
        
        //Orienteobjetintro objet = new ();

    }

}
