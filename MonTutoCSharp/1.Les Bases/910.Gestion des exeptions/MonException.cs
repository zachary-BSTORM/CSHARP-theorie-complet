using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonTutoCSharp._1.Les_Bases._910.Gestion_des_exeptions
{
    public class MonException : Exception
    {
        public MonException() : base("ma propre exception") 
        {
            
        }
    }
}
