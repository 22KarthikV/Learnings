using System.Xml.Linq;

namespace LinqXML
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Load XML document 
            XDocument doc = XDocument.Load("XMLFile1.xml");

            var query = from word in doc.Descendants("word")
                        where word.Value.Length <= 3
                        select word.Value;

            foreach (var item in query)
            {
                Console.WriteLine(item);
            }
        }
    }
}
