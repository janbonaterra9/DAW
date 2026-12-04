namespace catorze;

class Program
{
    static void Main(string[] args)
    {
        List<Cartro> cartrons = [];
        List<Jugador> jugadors = [
            new Jugador("Frederic"),
            new Jugador("Filomeno")
        ];
        
        foreach(Jugador jugador in jugadors)
        {
            cartrons.Add(new Cartro(2,12));
        }

        var quinJugadorEstaTirant = 0;

        while (CapJugadorHaAcabat(cartrons))
        {
            var punts = jugadors[quinJugadorEstaTirant].TiraElsDaus();
            Console.Write($"{jugadors[quinJugadorEstaTirant].Nom} treu {punts}");
            if(!cartrons[quinJugadorEstaTirant].Marca(punts))
            {
                quinJugadorEstaTirant = (quinJugadorEstaTirant + 1) % jugadors.Count;
                Console.Write(" ha  perdut el torn");
            }
            Console.WriteLine();
        }
        Console.WriteLine($"Ha guanyat en {jugadors[quinJugadorEstaTirant].Nom}");
    }

    static bool CapJugadorHaAcabat(List<Cartro> cartrons)
    {
        foreach(var cartro in cartrons)
        {
            if(cartro.HaAcabat()) return false;
        }
        return true;
    }
}