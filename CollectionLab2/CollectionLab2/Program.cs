namespace CollectionLab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //list operations
            Console.WriteLine("List operations");
            ListOps.CreateAndPopulateList();
            ListOps.DisplayListContent(ListOps.list);
            ListOps.InsertName(3, "Ragnar", ListOps.list);
            ListOps.DisplayListContent(ListOps.list);
            //ListOps.InsertName(15, "lagertha", ListOps.list);

            //Dictionary operations
            Console.WriteLine("Dictionary operations");
            DictionaryOps.CreateAndPopulateDictionary();
            DictionaryOps.DisplayDictionaryContent(DictionaryOps.dictionary);
            DictionaryOps.FindNameById(3);
            DictionaryOps.UpdateValue(4, "Jorah Mormont");

            Console.WriteLine("Stack operations");
            Stack<string> stack = new Stack<string>();
            stack.Push("danerys");
            stack.Push("Khal drogo");
            stack.Push("viscerion");

            foreach (string item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("===========================");
            Console.WriteLine("Queue operations");

            Queue<string> queue = new Queue<string>();
            queue.Enqueue("ragnar");
            queue.Enqueue("lagertha");
            queue.Enqueue("bjorn");
            queue.Enqueue("Ivar");
            foreach (string item in queue)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("===========================");
        }
    }

    class ListOps
    {
        // creating and populating the list
        public static List<string> list = new List<string>();
        public static void CreateAndPopulateList()
        {
            list.Add("Tyrion");
            list.Add("Jon Snow");
            list.Add("Arya");
            list.Add("Ned");
            list.Add("Robert");
            list.Add("Sansa");
            list.Add("Tom");
            list.Add("Margaery");
            list.Add("Oberyn");
            list.Add("Danaerys");
        }
        // displaying the list
        public static void DisplayListContent(List<string> list)
        {
            foreach (string item in list)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("==============================");
        }
        // function to add element to the list at particular index
        public static void InsertName(int index, string name, List<string> list)
        {
            if (index < list.Count)
            {
                list.Insert(index - 1, name);
            }
            else
            {
                throw new IndexOutOfRangeException();
            }
        }
    }

    class DictionaryOps
    {
        public static Dictionary<int, string> dictionary = new Dictionary<int, string>();
        public static void CreateAndPopulateDictionary()
        {
            dictionary.Add(1, "Tyrion");
            dictionary.Add(2, "Jon Snow");
            dictionary.Add(3, "Arya");
            dictionary.Add(4, "Ned");
            dictionary.Add(5, "Robert");
            dictionary.Add(6, "Sansa");
            dictionary.Add(7, "Tom");
            dictionary.Add(8, "Margaery");
            dictionary.Add(9, "Oberyn");
            dictionary.Add(10, "Danaerys");
        }
        // displaying the dictionary
        public static void DisplayDictionaryContent(Dictionary<int, string> dictionary)
        {
            foreach (KeyValuePair<int, string> item in dictionary)
            {
                Console.WriteLine($"{item.Key} : {item.Value}");
            }
            Console.WriteLine("==============================");
        }

        // displaying the value for given key
        public static void FindNameById(int key)
        {
            Console.WriteLine($"Value for the key {key} is {DictionaryOps.dictionary[key]}");
        }

        // function to update element in the dictionary 
        public static void UpdateValue(int key, string value)
        {
            Console.WriteLine($"Before updating the value for the key {key} is {DictionaryOps.dictionary[key]}");
            DictionaryOps.dictionary[key] = value;
            Console.WriteLine($"Updated  value for the key {key} is {DictionaryOps.dictionary[key]}");
        }

    }
}
