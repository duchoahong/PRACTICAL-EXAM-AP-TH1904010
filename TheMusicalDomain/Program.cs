using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Instrument> instruments = new List<Instrument>();
        instruments.Add(new Guitar("Fender Stratocaster", 1995, 6));
        instruments.Add(new Guitar("Gibson Les Paul", 2005, 6));
        instruments.Add(new Guitar("Ibanez Bass", 2010, 5));
        instruments.Add(new Piano("Yamaha C3", 2012, 88));
        instruments.Add(new Piano("Casio CDP", 2018, 76));

        Console.WriteLine("Music Store - Instruments");
        Console.WriteLine("========================");

        int index = 1;
        foreach (Instrument instrument in instruments)
        {
            Console.WriteLine("Instrument " + index);
            instrument.Display();
            instrument.Play();
            Console.WriteLine();
            index++;
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
