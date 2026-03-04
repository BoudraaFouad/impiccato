namespace impiccato
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string[] categoria = { "cibo", "serie tv", "arredamenti", "scuola", "corpo umano" };
            string[] pFacili = { "pizza", "friends", "sedia", "penna", "cuore" };
            string[] pMedie = { "lasagna", "the office", "tavolo", "matita", "polmone" };
            string[] pDifficili = { "carbonara", "the walking dead", "grondaia", "calcolatrice", "laringofaringe" };
            Console.WriteLine("benvenuto al gioco dell'impiccato");
            Console.WriteLine("scegli una categoria");
            Console.WriteLine("----------------------");
            Console.WriteLine("1. cibo");
            Console.WriteLine("2. serie tv");
            Console.WriteLine("3. arredamenti");
            Console.WriteLine("4. scuola");
            Console.WriteLine("5. corpo umano");
            Console.WriteLine("----------------------");
            int scelta = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("adesso scegli la difficoltà");
            Console.WriteLine("-----------------------");
            Console.WriteLine("1. facile");
            Console.WriteLine("2. media");
            Console.WriteLine("3. difficile");
            Console.WriteLine("-----------------------");
            int difficolta = Convert.ToInt32(Console.ReadLine());
            while (scelta < 1 || scelta > 5)
            {
                Console.WriteLine("non vabene");
                scelta = Convert.ToInt32(Console.ReadLine());
            }
            Random p = new Random();
            if (scelta == 1 && difficolta == 1)
            {
                int parola = p.Next(0, 5);
                

            }
            else if (scelta == 1 && difficolta == 2)
            {
                int parola = p.Next(0, 5);
            }
            else if (scelta == 1 && difficolta == 3)
            {
                int parola = p.Next(0, 5);

            }
            else if (scelta == 2 && difficolta == 1)
            {
                int parola = p.Next(0, 5);
            }
            else if (scelta == 2 && difficolta == 2)
            {
                int parola = p.Next(0, 5);
            }
            else if (scelta == 2 && difficolta == 3)
            {
                int parola = p.Next(0, 5);
            }
            else if (scelta == 3 && difficolta == 1)
            {
                int parola = p.Next(0, 5);
            }
            else if (scelta == 3 && difficolta == 2)
            {
                int parola = p.Next(0, 5);
            }
            else if (scelta == 3 && difficolta == 3)
            {
                int parola = p.Next(0, 5);
            }
        }
    }
}