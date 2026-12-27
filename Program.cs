
using System;

class Program
{
    static void Main(string[] args)
    {
        Random random = new Random();

        int oyunSayi = 0;
        int qazanilan = 0;
        int uduzulmus = 0;

        string cavab = "he";

        while (cavab == "he")
        {
            int eded = random.Next(1, 101);
            int cehd = 0;
            bool tapildi = false;

            Console.WriteLine("1-100 arasinda eded tap!");

            while (cehd < 7)
            {
                Console.Write("Texmin: ");
                int texmin = Convert.ToInt32(Console.ReadLine());

                cehd++;

                if (texmin == eded)
                {
                    Console.WriteLine("Duz tapdin!");
                    tapildi = true;
                    break;
                }
                else if (texmin < eded)
                {
                    Console.WriteLine("Daha boyuk!");
                }
                else
                {
                    Console.WriteLine("Daha kicik!");
                }
            }

            oyunSayi++;

            if (tapildi)
            {
                qazanilan++;
            }
            else
            {
                uduzulmus++;
                Console.WriteLine("Dogru eded: " + eded);
            }

            Console.Write("Yeniden oynamaq? (he/yox): ");
            cavab = Console.ReadLine().ToLower();
        }

        Console.WriteLine("\n===== STATISTIKA =====");
        Console.WriteLine("Oyun sayi: " + oyunSayi);
        Console.WriteLine("Qazanilan: " + qazanilan);
        Console.WriteLine("Uduzulmus: " + uduzulmus);
    }
}
