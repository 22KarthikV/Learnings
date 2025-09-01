namespace CollectionsAndGenericsAssessment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ClsPerson person1 = new ClsPerson { Name = "Aman" };
            ClsPerson person2 = new ClsPerson { Name = "Aryan" };
            ClsPerson person3 = new ClsPerson { Name = "Rithik" };
            ClsPerson person4 = new ClsPerson { Name = "Spoorthi" };
            ClsPerson person5 = new ClsPerson { Name = "Shrusti" };
            ClsPerson person6 = new ClsPerson { Name = "Megha" };

            List<ClsPerson> clsPeople = new List<ClsPerson>();
            clsPeople.Add(person1);
            clsPeople.Add(person2);     
            clsPeople.Add(person3);
            clsPeople.Add(person4);
            clsPeople.Add(person5);
            clsPeople.Add(person6);

            Console.WriteLine("Traversal using For each loop ");
            foreach (var person in clsPeople)
            {
                Console.WriteLine( person.Name);
            }
            Console.WriteLine("----------------------------------");

            Console.WriteLine("Traversal using for loop:");
            for (int i = 0; i < clsPeople.Count; i++)
            {
                Console.WriteLine(clsPeople[i].Name);
            }
            Console.WriteLine("----------------------------------");

            Console.WriteLine("\nTraversal using LINQ ForEach method:");
            clsPeople.ForEach(person => Console.WriteLine(person.Name));


        }
    }

    class ClsPerson
    {
        public string Name { get; set; }

    }
}
