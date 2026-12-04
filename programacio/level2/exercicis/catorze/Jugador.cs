namespace catorze;

public class Jugador
{
  static Random rnd = new Random();
  public string Nom { get; }
  public Jugador(string nom)
  {
    Nom = nom;
  }
  public int TiraElsDaus()
  {
    return rnd.Next(1, 7) + rnd.Next(1, 7);
    
  }
}