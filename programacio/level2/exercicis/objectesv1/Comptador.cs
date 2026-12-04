namespace objectesv1;

public class ComptadorCafe
{
  public int Comptador { get; private set; }

  public void BeuCafe(int quants = 1)
  {
    Comptador+= quants;
  }

  public void CafePerdut()
  {
    if(Comptador != 0)
    {
      Comptador--;
    }
  }

  public void NouDia()
  {
    Comptador = 0;
  }

}