namespace OutStandingPerson
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Person prof1 = new Professor{ Name = "Dr Vimal " , BookPublished=3 };
            Person prof2 = new Professor{ Name = "Dr Kamal " , BookPublished=5 };
            Person stud1 = new Student { Name = "Albert Jr", Percentage = 57 };
            Person stud2 = new Student { Name = "Aditya ", Percentage = 85 };
            Person stud3 = new Student { Name = "Shyam ", Percentage = 91.7 };

            List<Person> list = new List<Person>();
            list.Add(prof1);
            list.Add(prof2);
            list.Add(stud1 );
            list.Add(stud2);
            list.Add(stud3);

            Console.WriteLine("Printing the Outstanding Person ");
            Console.WriteLine("--------------------------------------------");

            foreach (var person in list)
            {
                if(person is Professor && person.IsOutstanding() == true )
                {
                    Professor professor = (Professor)person;
                    professor.Print();
                }
                if(person is Student && person.IsOutstanding() == true )
                {
                    Student student = (Student)person;
                    student.Display();
                }

            }
        }
    }



    //Person class
    abstract class Person
    {
        abstract public bool IsOutstanding();

        public string Name { get; set; }


    }
    //Professor clas
    class Professor : Person
    {
        public int BookPublished { get; set; }

        public void Print()
        {
            Console.WriteLine("Name of the Professor is : " + Name+ " and the Number of Books published is : "+ BookPublished);
        }
        public override bool IsOutstanding()
        {
            if (BookPublished >= 4)
            {
                return true;
            }
            return false;
        }
    }



    //Student class
    class Student : Person
    {
        public double Percentage { get; set; }

        public void Display()
        {
            Console.WriteLine("Name of the Student is : " + Name + " and the percentage obtained by the student is : " + Percentage);
        }
        public override bool IsOutstanding()
        {

            if (Percentage >= 85)
            {
                return true;
            }
            return false;
        }

    }
        
}
