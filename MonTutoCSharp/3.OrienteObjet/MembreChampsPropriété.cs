using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonTutoCSharp._3.OrienteObjet
{
    internal class MembreChampsPropriété
    {
        // les membres de la classe auront un acces par defaut private
        // les champs sont des variables qui sont declarées dans une classe
        // les propriétés sont des champs qui ont des accesseurs et des mutateurs
        // les propriétés permettent de controler l'acces aux champs
        // les propriétés permettent de controler la lecture et l'ecriture des champs
        // les propriétés permettent de controler la modification des champs
        // les propriétés permettent de controler l'acces aux champs

        // mefiez vous de l'intellisense qui vous propose de creer des propriétés automatiquement
        // utile mais vous devez savoir ce que vous faites


        // Portée Type Nom {accesseur mutateur}
        public int MyProperty { get; set; }


        // Propriété avec accesseur et mutateur permet de controler l'acces au champ
        private int _elementPrivé;

        public int elementPublique
        {
            get 
            { 
                return _elementPrivé; 
            }

            set 
            { 
                // if(value > 0) etc...
                _elementPrivé = value; 
            }
        }
    }
}