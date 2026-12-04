namespace castellDeSorra;

public class Jurat
{
    private int multiplicadorAltura;
    private int multiplicadorResistencia;
    private int multiplicadorOriginalitat;
    private Equip guanyador;

    public Jurat(int altura, int originalitat, int resistencia)
    {
        multiplicadorAltura = altura;
        multiplicadorResistencia = resistencia;
        multiplicadorOriginalitat = originalitat;
    }

    public void Valorar(List<Equip> equips)
    {
        var puntsMesGrans = 0;
        foreach (var equip in equips)
        {
            var punts = CalculaElsPunts(equip);

            if (punts > puntsMesGrans)
            {
                puntsMesGrans = punts;
                guanyador = equip;
            }
            
        }
    }

    private int CalculaElsPunts(Equip equip)
    {
        return equip.Castell.Altura * multiplicadorAltura 
               + equip.Castell.Resistencia * multiplicadorResistencia
               + equip.Castell.Originalitat * multiplicadorOriginalitat;
    }

    public string Resultat()
    {
        return $"Ha guanyat {guanyador.Nom} amb {CalculaElsPunts(guanyador)} punts";
    }
}