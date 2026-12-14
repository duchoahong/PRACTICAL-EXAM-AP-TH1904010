using System;

class Piano : Instrument
{
    private int numberOfKeys;

    public Piano(string name, int yearOfManufacture, int numberOfKeys)
        : base(name, yearOfManufacture)
    {
        this.numberOfKeys = numberOfKeys;
    }

    public int NumberOfKeys
    {
        get { return numberOfKeys; }
    }

    public override void Play()
    {
        Console.WriteLine("Playing: pressing the " + numberOfKeys + " keys of " + Name + ".");
    }

    public override void Display()
    {
        Console.WriteLine("Type: Piano");
        base.Display();
        Console.WriteLine("Number of keys: " + numberOfKeys);
    }
}
