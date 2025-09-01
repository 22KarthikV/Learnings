namespace GenericCollection
{
    internal class Program
    {

        //accept any type of datatype and dynamically increase the size of array and add it to the array
        static void Main(string[] args)
        {
            DynamicArray<int> array = new DynamicArray<int>(); //To store the value of different data types , just change the datatype of the class DynamicArray

            array.Add(1);
            array.Add(2);

            for(int i = 0;i< array.Count();i++)
            {
                Console.WriteLine(array.Get(i));
            }

        }
    }


    class DynamicArray<T>
    {
        

        //Array to store the values
        private T[] array = new T[10];
        int index = 0;

        
        //Method to add the value to the array
        public void Add(T value)
        {
            if(index < array.Length)
            {
                array[index++] = value;
            }
            else
            {
                Array.Resize(ref array, array.Length*2);
                array[index++] = value;
            }
        }

        //Method to count the number of values in array
        public int Count()
        {
                return index;

        }

        internal T Get(int i)
        {
            return array[i];
        }
    }
}
