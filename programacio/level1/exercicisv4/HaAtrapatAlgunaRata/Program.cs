using System.Net.NetworkInformation;
using Heirloom;
using Heirloom.Desktop;
namespace HaAtrapatAlgunaRata;

class Program
{
    static Image? gat;
    static Image? rata;
    static Rectangle posicio;
    static string[] ?posicions;
    static void Main(string[] args)
    {
        posicions = File.ReadAllLines("assets/posicions_gats_rates.txt");
        Application.Run(() =>
            {
                // Create a window
                var window = new Window("Gats i Rates", (1000, 700));
                
                // carregar imatges
                gat = new Image("assets/gat2s.png");
                rata = new Image("assets/rata.png");


                // Creates an update loop, this OnUpdate each iteration.
                var loop = GameLoop.Create(window.Graphics, OnUpdate);
                loop.Start(); // Go!

            });

            
    }
    private static void OnUpdate(GraphicsContext gfx, float dt)
    {
        gfx.Clear(Color.DarkGray);
        for(int i=0;i<posicions.Length;i++)
        {
            string[] actual = posicions[i]!.Split(";");
            posicio = new Rectangle(Convert.ToInt32(actual[actual.Length-2]), Convert.ToInt32(actual[actual.Length-1]), 32, 32);
            if(actual[0] == "GAT")
            {
                gfx.DrawImage(gat, posicio);
                
            } else
            {
                gfx.DrawImage(rata, posicio);
            }
        }
    }
}
