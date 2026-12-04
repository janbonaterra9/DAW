namespace compteBancari;

public class CompteBancari
{
  public int Compte { get; private set; }
  private List<string> Registre = [];
  public void Crear(int quantitatInicial = 0)
  {
    Compte = quantitatInicial;
    Registre.Add($"Creació del compte amb {quantitatInicial}");
  }
  public int Estat()
  {
    return Compte;
  }
  public void Depositar(int deposit)
  {
    Compte += deposit;
    Registre.Add($"Has depositat {deposit}€");
  }
  public void Retirar(int retir)
  {
    Compte -= retir;
    Registre.Add($"Has retirat {retir}€");
  }
  public string Historial()
  {
    return string.Join("\n", Registre);
  }
}