namespace Day7
{
    abstract class Vehicle
    {
        public string Name { get; set; }

        public Vehicle(string name)
        {
            Name = name;
        }

        public abstract void StartEngine();
        public virtual void StopEngine()
        {
            Console.WriteLine($"{Name} engine stopped.");
        }
    


    }

    class Car:Vehicle
    {
        public Car(string name) :base(name)
        {
           
        }
        public override sealed void StartEngine()
        {
            Console.WriteLine($"{Name} car engine started.");
        }
        public override void StopEngine()
        {
            Console.WriteLine($"{Name} Car engine stopped.");
        }


    }

    class Motorcycle:Vehicle
    {
        public Motorcycle(string name):base(name)
        {
           
        }
        public override void StartEngine()
        {
            Console.WriteLine($"{Name} motorcycle engine started.");
        }
        public override void StopEngine()
        {
            Console.WriteLine($"{Name} Motorcycle engine stopped.");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Car c1= new Car();
            //Car c2= new Car();

            //Motorcycle m1= new Motorcycle();
            //Motorcycle m2= new Motorcycle();
          

            Vehicle[] vehicles = { new Car("BMW"), new Motorcycle("RaceMotorCycle") };

            for(int i=0;i<vehicles.Length ;i++)
            {
                vehicles[i].StartEngine();
                vehicles[i].StopEngine();
            }

            // Change: Use foreach instead of an index.
            // Learning: foreach visits every vehicle in the array.
            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.StartEngine();
                vehicle.StopEngine();
            }


        }
    }
}
