using System;
using System.Collections.Generic;

class Sifaris
{
    public string SifarisVeren { get; set; }
    public string SifarisAlan { get; set; }
    public double Qiymet { get; set; }
    public DateTime Vaxt { get; set; }
}

class Program
{
    static void Main()
    {
        List<Sifaris> sifarisler = new List<Sifaris>();

        while (true)
        {
            Console.WriteLine("\n1. Sifaris elave et");
            Console.WriteLine("2. Sifarisleri goster");
            Console.WriteLine("0. Cixis");
            Console.Write("Secim et: ");
            string secim = Console.ReadLine();

            if (secim == "1")
            {
                Sifaris s = new Sifaris();

                Console.Write("Sifaris vereni daxil et: ");
                s.SifarisVeren = Console.ReadLine();

                Console.Write("Sifaris alanı daxil et: ");
                s.SifarisAlan = Console.ReadLine();

                Console.Write("Qiymeti daxil et: ");
                s.Qiymet = Convert.ToDouble(Console.ReadLine());

                s.Vaxt = DateTime.Now;

                sifarisler.Add(s);
                Console.WriteLine("Sifaris elave olundu!");
            }
            else if (secim == "2")
            {
                Console.WriteLine("\n--- Butun Sifarisler ---");

                foreach (var s in sifarisler)
                {
                    Console.WriteLine("----------------------");
                    Console.WriteLine("Sifaris Veren: " + s.SifarisVeren);
                    Console.WriteLine("Sifaris Alan: " + s.SifarisAlan);
                    Console.WriteLine("Qiymet: " + s.Qiymet + " AZN");
                    Console.WriteLine("Vaxt: " + s.Vaxt);
                }
            }
            else if (secim == "0")
            {
                break;
            }
            else
            {
                Console.WriteLine("Yanlis secim!");
            }
        }
    }
}