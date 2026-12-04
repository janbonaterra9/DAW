namespace catorze;

public class Cartro
{
  private List<int> numeros = [];

  public Cartro(int primer, int darrer)
  {
    for(int i=primer; primer<=darrer; primer++)
    {
      numeros.Add(i);
    }
  }
  public bool Marca(int numero)
  {
    if(numeros.Contains(numero))
    {
      numeros.Remove(numero);
      return true;
    }
    return false;
  }

  public bool HaAcabat()
  {
    return numeros.Count == 0;
  }
}