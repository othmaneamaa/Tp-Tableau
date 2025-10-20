class Personne : IComparable
{
    public string CIN { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public Personne() { }
    public Personne(string c, string n, string pr)
    {
        CIN = c;
        Nom = n;
        Prenom = pr;
    }
    public override string ToString()
    {
        return CIN + "\t" + Nom + "\t" + Prenom;
    }
    public int CompareTo(Object obj)
    {
        if (obj is Personne)
        {
            Personne p = (Personne)obj;
            return this.Nom.CompareTo(p.Nom);
        }
        else throw new ArgumentException("object not a person");
    }

}