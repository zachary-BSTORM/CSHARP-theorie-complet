using MonTutoCSharp._1.Les_Bases._910.Gestion_des_exeptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonTutoCSharp._910.Gestion_des_exeptions
{
    public class GestionExeptions
    {
        public void  afficherGestionExeptions()
        {
            // les exceptions permettent de gerer les erreurs sans stopper le programme
            // les exceptions sont des objets qui heritent de la classe Exception
            // les exceptions ont des cas particuliers comme DivideByZeroException, OverflowException

            // Vous pouvez creer vos propres exceptions en creant une classe qui herite de la classe Exception

            Console.WriteLine("entrez un nombre");
            try 
            { 

                int nb = int.Parse(Console.ReadLine());
                Console.WriteLine($" 1024 / {nb} = {1024/nb}");
            } 
            catch (DivideByZeroException ex) 
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("division par zero impossile");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine("la valeur depasse la capacité prevu");
                Console.WriteLine(ex.Message);
            }
            catch (MonException ex)
            {
                //exeptions generale
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                //exeptions generale
                Console.WriteLine(ex.Message);
            }
            finally 
            {
                //execution finale facultative
                Console.WriteLine("finally");
            }
        }
    }
}
