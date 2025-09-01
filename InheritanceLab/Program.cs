using System.ComponentModel.DataAnnotations;

namespace InheritanceLab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Area Calculator");
            Console.WriteLine("---------------------------------------- ");

            Ishape[] ishapes = new Ishape[]
            {
                new Circle{Radius = 5},
                new Rectangle{ Length=4.3, Breadth= 6.1 },
                new Triangle{B=6,H= 3 }
            };

            foreach (var shape in ishapes)
            {
                Console.WriteLine("The area of " + shape.GetType().Name + " is " + shape.CalculateArea());
                Console.WriteLine();
                Console.WriteLine("---------------------------------------------------");
                
            }

        }
    }

}
