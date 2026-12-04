namespace ex1;

class Rectangle
{
  private int Altura { get; set; }
  private int Amplada { get; set; }
  public Rectangle(int altura, int amplada)
  {
    Altura = altura;
    Amplada = amplada;
  }

  public int CalcularArea()
  {
    return Altura * Amplada;
  }
  public int CalcularPerimetre()
  {
    return (Altura + Amplada) * 2;
  }
  public void CambiarAltura(int novaAltura)
  {
    Altura = novaAltura;
  }
  public void CambiarAmplada(int novaAmplada)
  {
    Amplada = novaAmplada;
  }
}
