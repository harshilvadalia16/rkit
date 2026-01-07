using System;

class Printer {
	public virtual void show()
	{
		Console.WriteLine("Display dimension : 6*6");
	}
	
	public virtual void print()
	{
		Console.WriteLine("Printer printing....\n");
	}
}

class LaserJet : Printer 
{
	sealed override public void show()
	{
		Console.WriteLine("Display dimension : 12*12");
	}
	override public void print()
	{
		Console.WriteLine("Laserjet printer printing....\n");
	}
}

// Officejet class cannot override show function as it is sealed in LaserJet class.
class Officejet : LaserJet 
{
	
	override public void print()
	{
		Console.WriteLine("Officejet printer printing....");
	}
}

class Geeks 
{
	static void Main(string[] args)
	{
		Printer p = new Printer();
		p.show();
		p.print();

		Printer ls = new LaserJet();
		ls.show();
		ls.print();

		Printer of = new Officejet();
		of.show();
		of.print();
	}
}