namespace objectesv2;

class Program
{
    static void Main(string[] args)
    {
        var diposit = new Diposit(10f);

        Console.WriteLine("Percentatge: " + diposit.Quantitat);

        diposit.Omplir(3f);
        Console.WriteLine("Percentatge: " + diposit.Quantitat);

    }
}
