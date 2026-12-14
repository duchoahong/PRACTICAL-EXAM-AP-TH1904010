using System;

class Guitar : Instrument
{
    private int numberOfStrings;

    public Guitar(string name, int yearOfManufacture, int numberOfStrings)
        : base(name, yearOfManufacture)
    {
        this.numberOfStrings = numberOfStrings;
    }

    public int NumberOfStrings
    {
        get { return numberOfStrings; }
    }

    public override void Play()
    {
        Console.WriteLine("Playing: strumming the " + numberOfStrings + " strings of " + Name + ".");
    }

    public override void Display()
    {
        Console.WriteLine("Type: Guitar");
        base.Display();
        Console.WriteLine("Number of strings: " + numberOfStrings);
    }
}
