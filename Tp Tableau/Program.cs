using System.Collections;
using System.Net;

class Program
{
    static void Main(string[] args)
    {
        // Tp1 Tableau
        /*Client[] t = new Client[3];
        t[0] = new Client("Alami", "ali", 2, 16);
        t[1] = new Client("Alami", "fati", 2, 16);
        t[2] = new Client("salmi", "ahmed", 4, 17);

        // afficher tous les éléments du tableau t
        foreach (Client a in t) Console.WriteLine(a.ToString());

        Client c = new Client("Alami", "fati", 2, 16);
        // chercher la position de la première occurrence de c dans le tableau t
    int i = Array.IndexOf(t, c);
        Console.WriteLine("la position de c est: " + i);
        // chercher la position de la dernière occurrence de c dans le tableau t
    i = Array.LastIndexOf(t, c);
        Console.WriteLine("la position de c est: " + i);
        //Récuppérer la longueur de la dimension 0 du tableau t
        Console.WriteLine("longueur=: " + t.GetLength(0));

        Client[] T = new Client[3];
        // copier les 3 premiers éléments du tableau t dans T
        Array.Copy(t, T, 3);
        //copier tous les éléments de t dans T à partir de la position 0 dans T
    t.CopyTo(T, 0);
        // tester si t et T sont egaux (egalité de référence)
        bool res = Array.Equals(t, T);
        Console.WriteLine("res= " + res);
        // affecte null à la case 2, le dernier parametre (1) désign le nombre de cases auxquelles on veut affecter null
    Array.Clear(T, 2, 1);

        // redimensioner le tableau T
        Array.Resize(ref T, 2);
        foreach (Client a in T) Console.WriteLine(a.ToString());
        // recupperer le type
        Console.WriteLine("type: " + t.GetType());

        Console.Read();*/

        //Tp2 ArrayList

        /*ArrayList liste = new ArrayList();
        string[] noms = new string[] { "badr", "sami", "Paul",
"lamiae", "yassine", "salma" };
        liste.AddRange(noms);
        liste.Remove("sami");
        liste.RemoveAt(0);
        for (int i = 0; i < liste.Count; i++)
            Console.WriteLine(liste[i].ToString());
        liste.RemoveRange(0, 2);
        Console.WriteLine("***************liste finale************");
        for (int i = 0; i < liste.Count; i++)
            Console.WriteLine(liste[i].ToString());*/

        //Tp3 liste générique
        /*List<string> noms = new List<string>();
        Console.WriteLine("\nCapacity: {0}", noms.Capacity);
        noms.Add("salwa");
        noms.Add("adil");
        noms.Add("samir");
        noms.Add("imane");
        noms.Add("issam");
        Console.WriteLine();
        foreach (string nom in noms)
        {
            Console.WriteLine(nom);
        }
        Console.WriteLine("\nCapacity: {0}", noms.Capacity);
        Console.WriteLine("Count: {0}", noms.Count);
        Console.WriteLine("\nContains(\"samir\"): {0}",
        noms.Contains("samir"));
        Console.WriteLine("\nInsert(2, \"jihane\")");
        noms.Insert(2, "jihane");
        Console.WriteLine();
        foreach (string nom in noms)
        {
            Console.WriteLine(nom);
        }
        Console.WriteLine("\nnoms[3]: {0}", noms[3]);
        Console.WriteLine("\nRemove(\"adil\")");
        noms.Remove("adil");
        Console.WriteLine();
        foreach (string nom in noms)
        {
            Console.WriteLine(nom);
        }
        noms.TrimExcess();
        Console.WriteLine("\nTrimExcess()");
        Console.WriteLine("Capacity: {0}", noms.Capacity);
        Console.WriteLine("Count: {0}", noms.Count);
        noms.Clear();
        Console.WriteLine("\nClear()");
        Console.WriteLine("Capacity: {0}", noms.Capacity);
        Console.WriteLine("Count: {0}", noms.Count);
        Console.Read();*/

        //Tp4 Hashtable
        Hashtable t = new Hashtable();

        /***********************Ajout****************************************/
        t.Add("A1", "ali");
        t.Add("A2", "yassine");
        t.Add("A3", "hamza");
        t.Add("A4", "salma");
        /*******************Affichage de l'élément ayant comme clé A2********/
        Console.WriteLine(t["A2"]);

        /**************Affichage des éléments du hashtable*******************/
        // DictionaryEntry: Définit une paire clé/valeur du hashtable
        foreach (DictionaryEntry d in t)
        {
            Console.WriteLine(d.Key + "\t" + d.Value);
        }
        /************* Gestion de l'exception si la clé existe déjà**********/
        try
        {
            t.Add("A2", "sofia"); // la clé A2 existe déjà
        }
        catch
        {
            Console.WriteLine("un élément existe déjà avec cette clé"); }
       
/***********Modifier un élément à partir de sa clé => si l'élément
existe il sera modifié sinon, il sera créé*************************/

       t["A3"] = "hind";
            Console.WriteLine("la valeur associée à la clé A3 est: "+t["A3"]);
           
            t["A6"] = "hicham";
            Console.WriteLine("la valeur associée à la clé A6 est:" +
           t["A6"]);
            /************* Vérifier si une clé existe déjà********************/
            if (t.Contains("A5") == false)
            {
                t.Add("A5", "anas");
            }
            else Console.WriteLine("clé déjà existante");
            /************* Vérifier si une valeur existe déjà********************/
            if (t.ContainsValue("anas") == true) Console.WriteLine("valeur existante");

           /**************Affichage des clés du hashtable*******************/
 foreach (string s in t.Keys)
            {
                Console.WriteLine(s);
            }
            /**************Affichage des valeurs du hashtable*******************/
            foreach (string s in t.Values)
            {
                Console.WriteLine(s);
            }
            /*********************Supprimer une valeur associée à une clé*******/
            t.Remove("A1");

            /**************Affichage des éléments du hashtable*******************/
            foreach (DictionaryEntry d in t)
            {
                Console.WriteLine(d.Key + "\t" + d.Value);
            }
            Console.Read();

        //Tp5 Gestion des exceptions
        /*Personne p = new Personne("asri", "yassine", 23);
        p.afficher();

        Console.WriteLine("donner l'age");
        try
        {
            p.Age = int.Parse(Console.ReadLine());
        }
        catch (ErreurAgeException e)
        {
            Console.WriteLine(e.Message);
        }
        p.afficher();
        Console.Read();*/


    }
}