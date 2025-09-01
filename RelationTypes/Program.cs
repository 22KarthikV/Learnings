namespace RelationTypes
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Program p = new Program();
            Product prod = new Product();
            Product prod1 = new Product(1,"Apple");
            Product prod2 = new Product(1,"Apple",230);

            //To use the best way to declare the objects we can use object inititalization syntax mentioned below

            Product p3 = new Product 
            { 
                ProductID = 3, 
                ProductName = "Orange" 
            };
            Product p4 = new Product 
            { 
                ProductName = "Banana", 
                ProductID = 4
            };

            //If i require an object to store some values for a class that doesnt exist , then i can use "var"

            var p5 = new
            {
                ProductId = 5,
                ProductName = "Chikoo"
            };

            //Limitation of this is that it is read only, it cannot return anything back. Just used for the purpose to store and use.
            //There is only get property for "var" and there is no set
            //"p5.ProductId = 6;" --> throws error as we cannot set properties to var objects
        }
    }

    class Person
    {
        string name; //Access specifier is private by default
        int age; //Access specifier is private by default

        //Best practice is to keep the member variables as private

        /*public void SetAge(int age)
        {
            if (age > 0)
            {
                this.age = age;
            }
            else
            {

                this.age = 1; 
            }
        }

        public int GetAge()
        {

            return age; 
        }
        */

        //Avoid using the above style to set and get

        //Better way to use getters and setters can be Properties
        //Properties does not take any parameter , therefore while setting , we use keyword called value 

        public int Age
        {
            get
            {
                return age;
            }
            set
            {
                if (age > 0)
                {
                    this.age = value;
                }
                else
                {
                    this.age = 1;
                }
            }
        }

        /*public string Name
        {
            get
            {
                return name;
            }
            set
            {
                this.name = value;
            }
        
        }
        */

        //As long as there is no specific business logic we can just use get;  and set;

        public string Name //automatic properties
        {
            get; //return name;
            set; //name= value; 

        }

        //when using automatic properties, there is no need of backingfield ie , we dont have to even declare the variable "string name"

        public string Gender //automatic property
        {
            get;
            set;
        }

        //shortcut to use properties is - prop <type and enter tab>

    }
    class Product
    {
        private int v;

        //shortcut to create a constructor is - "ctor"
        //Remeber when we are creating a parameterised constructor , we have to also create a default constructor
        public Product()
        {
            
        }

        public Product(int id, string pname)
        {
            this.ProductID = id;
            this.ProductName = pname;
        }

        public Product(int id, string pname, int p_price) : this(id, pname)
        {
            this.Productprice = p_price;
        }

        public int ProductID { get; set; }

        public string ProductName { get;  set; }
        //To make the property as read only for an automatic property --> make the set as private.

        public int Productprice { get; set; }




    }

}
