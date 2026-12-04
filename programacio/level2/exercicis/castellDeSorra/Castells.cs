namespace castellDeSorra;

public class Castell
{
    public int Altura { get; }
    public int Originalitat { get; }
    public int Resistencia { get; }

    public Castell(int altura, int originalitat, int resistencia)
    {
        Altura = altura;
        Originalitat = originalitat;
        Resistencia = resistencia;
    }
}