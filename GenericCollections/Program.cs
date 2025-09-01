namespace GenericCollections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("LISTS");
            //Creating List to store values
            List<int> list = new List<int>();
            //When capacity isnt mentioned by default it is 0
            //When one value is entered , the capacity changes to 4 , and resizes in multiple of 4, like 4,8,16......
            list.Add(1);
            list.Add(2);
            list.Add(3);

            //To save excess of memory wastage, we can trim the list
            list.TrimExcess();

            //to Know the capacity of the list
            Console.WriteLine("capacity of the list is " + list.Capacity);
            Console.WriteLine();

            //To print the list elements 
            Console.WriteLine("The elements in the list are ");
            foreach (var lists in list)
            {
                Console.WriteLine(lists);
            }

            Console.WriteLine();
            Console.WriteLine("Product class");

            //creating a list of product class
            List<Product> products = new List<Product>();

            //Adding the product to the list
            products.Add(new Product { Id = 111, Name = "product 1", Price = 20000 });
            products.Add(new Product { Id = 222, Name = "product 2", Price = 30000 });
            products.Add(new Product { Id = 333, Name = "product 3", Price = 10000 });



            //Call the sort function
            products.Sort(new ProductNameComparer());


            //Display the list of products
            foreach (Product item in products)
            {
                Console.WriteLine("Product Id is : " + item.Id);
                Console.WriteLine("Product Name is : " + item.Name);
                Console.WriteLine("Product Price is : " + item.Price);

                Console.WriteLine("----------------------------------------------------");
            }


            //When we want to implement a structure that returns the last entered item we can use Stack

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("STACK");

            Stack<int> stack = new Stack<int>();
            //to add elements to stack
            stack.Push(1);
            stack.Push(2);
            Console.WriteLine("The pushed elements in stack are");
            foreach (int stacks in stack)
            {
                Console.WriteLine(stacks);
            }
            //to remove element from stack
            stack.Pop();

            //To see the element without removing from stack
            Console.WriteLine("The stack element at top");
            Console.WriteLine(stack.Peek() + " --> Peek function");

            Console.WriteLine("The stack elements after popping are");
            foreach (int stacks in stack)
            {
                Console.WriteLine(stacks);
            }


            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("DICTIONARY <Key,value>");

            //declaring a dictionary
            Dictionary<int,string> result = new Dictionary<int,string>(); //value field can be on any type, say string, object, list etc...
            result[123] = "pass";
            result[124] = "pass";
            result[125] = "Fail";

            //To display the value in the dictionary
            foreach (KeyValuePair<int,string> item in result)
            {
                Console.WriteLine("The dictionary key " + item.Key + " has the value " + item.Value);

            }

            //To print the day when the user enters the number 
            Dictionary<int, string> day = new Dictionary<int, string> 
            { 
                {1, "Sunday" }, 
                {2, "Monday" } ,
                {3,"Tuesday" },
                {4,"Wednesday" },
                {5,"Thursday" },
                {6,"Friday" },
                {7,"Saturday" },
            
            };

            //Accept the day from the user
            Console.WriteLine("Ente the Number for which you wish to see the day ");
            int num = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Your day is "+ day[num]);





            Console.ReadLine();

        }
    }

    class Product /*: IComparable<Product>*/ // IComparable is used when we have the source code with is , what happens when we dont have the source code?
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }

        /*public int CompareTo(Product? other)
        {
            if (this.Price > other.Price) return 1;
            else return -1;
        }*/
    }

    //Now if we want to sort on different properties , We have to use IComparer<>
    class ProductNameComparer : IComparer<Product>
    {
        public int Compare(Product? x, Product? y)
        {
            //Sort in ascending order
            if (x.Name.CompareTo(y.Name) > 1) return -1;
            else return -1;
        }
    }

    class ProductPriceComparer : IComparer<Product>
    {
        public int Compare(Product? x, Product? y)
        {
            
            if(x.Price> y.Price) return 1; // for desending return -1
            else return -1; //for desending return 1
        }
    }

}
