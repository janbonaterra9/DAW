namespace objectesv2;

class Diposit
{
  private float quantitat;
  public float Quantitat
  {
    get { 
      var percentatge = quantitat / MaximaCapacitat*100;
      return percentatge; 
    }
  }
  
  private float MaximaCapacitat;

  public Diposit(float maxim)
  {
    MaximaCapacitat = maxim;
    quantitat = 0;
  }

  public void Omplir(float quantitatAfegida)
  {
    if(Quantitat + quantitatAfegida > MaximaCapacitat)
    {
      quantitat = MaximaCapacitat;
    } 
    else
    {
      quantitat += quantitatAfegida;
    }
  }

  public void Consumir(float quantitatGastada)
  {
    if(Quantitat - quantitatGastada < 0)
    {
      quantitat = 0;
    }
    else
    {
      quantitat -= quantitatGastada;
    }
  }
}