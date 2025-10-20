using System;
using System.Collections.Generic;
using System.Text;

namespace Tp_Tableau.Tp5
{
    class ErreurAgeException : Exception
    {
        public ErreurAgeException()
        {
            Console.WriteLine("Erreur: Age négatif");
        }
    }
}

