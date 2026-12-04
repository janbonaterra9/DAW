namespace castellDeSorra;

public class Equip
{
    public string Nom { get; }
    public Castell Castell { get; }
  
    public Equip(string nom, Castell castell)
    {
        Nom = nom;
        Castell = castell;
    }
}