using System.Numerics;
using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CollectionsAndGenericLab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Create a list to store the valued entered by the user
            List<int> list = new List<int>();

            bool acceptFlag = true;

            while (acceptFlag)
            {
                Console.WriteLine("Enter some integer");
                int num = Convert.ToInt32(Console.ReadLine()); 
                list.Add(num); // adding the number to list

                Console.WriteLine("Do you want to continue? Y/N");
                string accept = Console.ReadLine().ToUpper();
                if (accept =="Y")
                {
                    acceptFlag = true;
                }
                else
                {
                    acceptFlag = false;
                }
            }

            //3.Display the number of integers in the list.
            Console.WriteLine("The number of integers in the list is "+ list.Count);


            //4.Take average of all integer values. Insert the value at middle position of the list. Display the complete list on console.
            int avg = 0;
            Console.WriteLine("Inserting the average of the list element at the middle index ");
            if(list.Count > 0)
            {
                avg = (int)list.Average();

                int middleIndex = list.Count % 2 == 0 ? (list.Count / 2) : ((list.Count / 2) + 1);
                list.Insert(middleIndex, avg);

            }

            Console.WriteLine();
            Console.WriteLine("The new List is ");
            foreach (int i in list)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();


            //5. Remove an item from 2nd position of list
           
            list.RemoveAt(1);
            
            Console.WriteLine("List after removing the 2nd item:");
            foreach (var i in list)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();


            //6. Remove the ‘average value’ item inserted in the list
            
             
                

            
            list.Remove(avg);

            Console.WriteLine("List after removing the Average element is");
            foreach (var i in list)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();






        }
    }
}
