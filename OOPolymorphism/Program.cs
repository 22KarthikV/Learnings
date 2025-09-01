namespace OOPolymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //Dynamic polymorphism follows the rule that "Base class reference variable can hold the derived class objects"
            //IEngine engine = new DieselEngine();
            //engine.Start();
            //engine.Stop();

            //Console.WriteLine("Driving vehicle");
            //DriveVehicle(new PetrolEngine());

            HybridEngine he = new HybridEngine(); //Creating object of Hybrid engine

            //adding all the engines to list of HybridEngines
            he.engines.Add(new PetrolEngine());
            he.engines.Add(new DieselEngine());
            he.engines.Add(new GasEngine());

            //Calling the functions of Hybrid engines
            he.Start();
            he.Stop();

            Console.WriteLine();
            DriveVehicle(new PetrolEngine()); // calls the Methods of Derived class by using the reference variable of Base class

        }

        static void DriveVehicle(IEngine ie)
        {
            ie.Start();
            ie.Stop();
        }


    }

    //Interface serves as a contract to other classes and says what they should follow
    //Interfaces have access type public by default
    //the return type of methods of interfaces need not be specified
    interface IEngine
    {
        void Start();
        void Stop();
    }

    //Whem implementing the Interface by inherting it , use CTRL + . over the interface to automatically implement its methods

    class DieselEngine : IEngine
    {
        public void Start()
        {
            Console.WriteLine("Starting Diesel Engine");
        }

        public void Stop()
        {
            Console.WriteLine("Stopping Diesel Engine");
        }
    }
    class PetrolEngine : IEngine
    {
        public void Start()
        {
            Console.WriteLine("Starting Petrol Engine");
        }

        public void Stop()
        {
            Console.WriteLine("Stopping Petrol Engine");
        }
    }

    class GasEngine : IEngine
    {
        
        public void Start()
        {
            Console.WriteLine("Strating Gas engine");
        }

        public void Stop()
        {
            Console.WriteLine("Stoping Gas engine");
        }
    }

    class HybridEngine 
    { 
        public List<IEngine> engines = new List<IEngine>(); // Hybrid Engines has many IEngines --> Design principle used is - Program to interface 

        public void Start()
        {
            foreach (IEngine engine in engines)
            {
                engine.Start();
            }
        }
        public void Stop()
        {
            foreach (IEngine engine in engines)
            {
                engine.Stop();
            }
        }
    }
}
