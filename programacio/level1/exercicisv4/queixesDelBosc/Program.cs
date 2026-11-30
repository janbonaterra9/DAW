namespace queixesDelBosc;

class Program
{
    static void Main(string[] args)
    {
        string[] queixes = File.ReadAllLines("queixes.txt");
        List<List<string>> personatges = [];

        for(int i=0; i<queixes.Length; i++)
        {
            if(ConteUnaUrgencia(queixes, i))
            {
                string[] frase = queixes[i].Split(' ');
                string fraseNeta = NeteijarLaFrase(queixes[i]);

                string buscat = frase[2].Trim().ToLower();
                if (!personatges[0].Contains(buscat))
                {
                    personatges[0].Add(buscat);   
                }

                int posicioPersonatge = personatges[0].IndexOf(buscat);

                bool acabat = false;
                int index = 1;
                while(!acabat)
                {
                    if (!personatges[index][posicioPersonatge].Any())
                    {
                        personatges[index][posicioPersonatge] = $"{fraseNeta}";
                        acabat = true;
                    }
                    index++;
                }

            }
        }
    }
    static bool ConteUnaUrgencia(string[] queixes, int i)
    {
        string[] frase = queixes[i].Split(' ');
        for(int j=0; j<frase.Length; j++)
        {
            if(frase[j].Trim().ToLower() == "socors" || frase[j].Trim().ToLower() == "urgència" || frase[j].Trim().ToLower() == "llop")
            {
                return true;
            }
        }
        return false;
    }
    static string NeteijarLaFrase(string frase)
    {
        string fraseNeta = "";
        for(int i=0; i<frase.Length; i++)
        {
            if(frase[i] == '>')
            {
                fraseNeta += frase[(i+1)..];
            }
        }    
        if(fraseNeta[fraseNeta.Length-1] != '.')
        {
            fraseNeta+=".";
        }

        return fraseNeta;
    }
}