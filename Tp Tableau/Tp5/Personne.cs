using System;
using System.Collections.Generic;
using System.Text;

namespace Tp_Tableau.Tp5
{
    class Personne
    {
        private string nom;
        private string prenom;
        private int age;
        private static int nbPersonnes;

        public Personne()
        {
            nbPersonnes++;
        }
        public Personne(string nom, string prenom, int age)
        {
            // si l’age est négatif on declenche une exception
            if (age <= 0) throw new ErreurAgeException();
            this.nom = nom;
            this.prenom = prenom;
            this.Age = age;
            nbPersonnes++;
        }
        public Personne(Personne p)
        {
            nom = p.Nom;
            prenom = p.Prenom;
            Age = p.Age;
            nbPersonnes++;
        }
        public int Age
        {
            get { return this.age; }
            set { age = value; }
        }
        public string Nom
        {
            get { return this.nom; }
            set { this.nom = value; }

        }
        public string Prenom
        {
            get { return this.prenom; }
            set { this.prenom = value; }
        }
        public static int NbPersonnes
        {
            get { return nbPersonnes; }
        }
        public void afficher()
        {
            Console.WriteLine("nom: " + nom + "\tprenom: " + prenom +"\tage: " + Age);
        }


    }

}
