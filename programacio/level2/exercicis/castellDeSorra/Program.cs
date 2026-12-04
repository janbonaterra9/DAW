namespace castellDeSorra;

class Program
{
    static void Main(string[] args)
    {
        // Definir Variables
        List<Equip> equips =
        [
            new("Els Crancs", new Castell(40, 8, 6)),
            new("Les Gavines", new Castell(35,9, 8)),
            new("Els Pops", new Castell(50, 6, 7))
        ];
        Jurat jurat = new Jurat(2, 10, 5);
        
        jurat.Valorar(equips);
        Console.WriteLine(jurat.Resultat());
    }
}
