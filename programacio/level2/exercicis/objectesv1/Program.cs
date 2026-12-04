namespace objectesv1;

class Program
{
    static void Main(string[] args)
    {
        ComptadorCafe cafe = new ComptadorCafe();

        cafe.BeuCafe(2);
        cafe.BeuCafe();

        Console.WriteLine($"Cafes: {cafe.Comptador}");
    }
}
