using System.Threading.Tasks.Dataflow;

namespace compteBancari;

class Program
{
    static void Main(string[] args)
    {
        CompteBancari banc = new CompteBancari();

        int quantitatInicial = 100;
        banc.Crear(quantitatInicial);
        Console.WriteLine($"S'ha creat un compte amb la quantitat inicial de {quantitatInicial} euros");

        int retirar = 30;
        banc.Retirar(retirar);
        Console.WriteLine($"Has tingut que pagar la llum i t'has gastat {retirar} euros");

        int estat = banc.Estat();
        Console.WriteLine($"Ara mateix tens {estat} euros en el banc");

        int depositar = 200;
        banc.Depositar(depositar);
        estat = banc.Estat();
        Console.WriteLine($"T'has trobat un billet de {depositar} al terra i ara tens {estat} euros al banc");

        string historial = banc.Historial();

        Console.WriteLine(historial);
    }
}
