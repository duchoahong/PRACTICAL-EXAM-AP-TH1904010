using System;

abstract class Instrument
{
    private string name;
    private int yearOfManufacture;

    protected Instrument(string name, int yearOfManufacture)
    {
        this.name = name;
        this.yearOfManufacture = yearOfManufacture;
    }

    public string Name
    {
        get { return name; }
    }

    public int YearOfManufacture
    {
        get { return yearOfManufacture; }
    }

    public abstract void Play();

    public virtual void Display()
    {
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Year of manufacture: " + yearOfManufacture);
    }
}
