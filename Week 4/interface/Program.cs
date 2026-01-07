using System;

interface Vehicle{
	void speedUp(int a);
}

class Bicycle : Vehicle{
	int speed;

	public void speedUp(int increment){
		speed = speed + increment;
	}

	public void CheckSpeed(){
		Console.WriteLine("speed: " + speed);
	}
}
class Bike : Vehicle{
	int speed;
  
	public void speedUp(int increment){
		speed = speed + increment;
	}

	public void CheckSpeed(){
		Console.WriteLine("speed: " + speed);
	}
}

class Geeks
{
	public static void Main(String[] args)
	{
		// creating an objct of Bicycle doing some operationss 
		Bicycle bicycle = new Bicycle();
		bicycle.speedUp(3);

		Console.WriteLine("Bicycle present state :");
		bicycle.CheckSpeed();

		// instance of bike
		Bike bike = new Bike();
		bike.speedUp(4);

		Console.WriteLine("Bike present state :");
		bike.CheckSpeed();
	}
}