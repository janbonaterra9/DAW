using System.Drawing;

namespace ex1;

class Program
{
    static void Main(string[] args)
    {
        Rectangle rectangle = new Rectangle(2, 4);

        Console.WriteLine(rectangle.CalcularPerimetre());
        rectangle.CambiarAltura(8);
        Console.WriteLine(rectangle.CalcularArea());
    }
}
