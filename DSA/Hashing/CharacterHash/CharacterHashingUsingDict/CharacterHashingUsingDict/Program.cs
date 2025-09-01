namespace CharacterHashingUsingDict
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the string characters:");
            string s = Console.ReadLine();

            // Create a Dictionary to store character frequencies
            Dictionary<char, int> charFrequency = new Dictionary<char, int>();

            // Precompute: Populate the Dictionary with character frequencies
            foreach (char c in s)
            {
                if (charFrequency.ContainsKey(c))
                {
                    charFrequency[c] += 1; // Increment count if character exists
                }
                else
                {
                    charFrequency[c] = 0; // Initialize count if character doesn't exist
                }
            }

            // Output the character frequency
            Console.WriteLine("The character frequencies are:");
            foreach (var entry in charFrequency)
            {
                Console.WriteLine($"{entry.Key}: {entry.Value}");
            }

            Console.WriteLine("Enter the number of queries:");
            int q = Convert.ToInt32(Console.ReadLine());

            // Query the frequency of characters
            while (q > 0)
            {
                Console.WriteLine("Enter the alphabet whose count you want to see:");
                char alpha = Convert.ToChar(Console.ReadLine());

                if (charFrequency.ContainsKey(alpha))
                {
                    Console.WriteLine($"The count of '{alpha}' is: {charFrequency[alpha]}");
                }
                else
                {
                    Console.WriteLine($"The character '{alpha}' does not appear in the string.");
                }

                q--;
            }
        }
    }
}
