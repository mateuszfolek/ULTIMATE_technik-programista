namespace Zadanie1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(Haslo.GenerujHaslo());        
            }
        }
    }
    public class Haslo
    {
        public static Random rand = new Random();
        public static string GenerujHaslo() 
        {
            string litery = "abcdefghijklmnopqrstuvwxyz";
            string dużelitery = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string alfanumeryczne = "1234567890";
            string znakispecjalne = "!@#$%^&*()_+";
            List<char> znakiwylosowane = new List<char>();
            List<char> wynik = new List<char>();

            while(znakiwylosowane.Count < 3)
            {
                char litera = litery[rand.Next(litery.Length)];
                if (!znakiwylosowane.Contains(litera)) znakiwylosowane.Add(litera);
            }
            while (znakiwylosowane.Count < 6)
            {
                char litera = dużelitery[rand.Next(dużelitery.Length)];
                if (!znakiwylosowane.Contains(litera)) znakiwylosowane.Add(litera);
            }
            while (znakiwylosowane.Count < 9)
            {
                char litera = alfanumeryczne[rand.Next(alfanumeryczne.Length)];
                if (!znakiwylosowane.Contains(litera)) znakiwylosowane.Add(litera);
            }
            while (znakiwylosowane.Count < 12)
            {
                char litera = znakispecjalne[rand.Next(znakispecjalne.Length)];
                if (!znakiwylosowane.Contains(litera)) znakiwylosowane.Add(litera);
            }

            while(wynik.Count < 12)
            {
                char litera = znakiwylosowane[rand.Next(znakispecjalne.Length)];
                if (!wynik.Contains(litera)) wynik.Add(litera);
            }
            return string.Join("", wynik);
        }
    } 
}