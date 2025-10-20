public class Client
{
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public int Code { get; set; }
    public int Age { get; set; }

    public Client(string nom, string prenom, int code, int age)
    {
        Nom = nom;
        Prenom = prenom;
        Code = code;
        Age = age;
    }

    public override string ToString()
    {
        return $"Nom: {Nom}, Prenom: {Prenom}, Code: {Code}, Age: {Age}";
    }

    public override bool Equals(object obj)
    {
        if (obj is Client other)
        {
            return Nom == other.Nom &&
                   Prenom == other.Prenom &&
                   Code == other.Code &&
                   Age == other.Age;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Nom, Prenom, Code, Age);
    }
}