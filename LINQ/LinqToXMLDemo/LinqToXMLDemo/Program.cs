using System.Diagnostics;
using System.Xml.Linq;

namespace LinqToXMLDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //load the xml document
            XDocument xml = XDocument.Load("XMLFile.xml");

            //get all title of the books and display
            Console.WriteLine("Printing all title");
            var allTitles = from title in xml.Descendants("title")
                            select title.Value;

            foreach (var title in allTitles) { Console.WriteLine(title); }
            Console.WriteLine("---------------------------------------------");

            //To get first 3 titles and display
            Console.WriteLine("Printing only the three title");
            var firstTitle = (from title in xml.Descendants("title")
                             select title.Value).Take(3);

            foreach (var title in firstTitle) { Console.WriteLine(title); }
            Console.WriteLine("---------------------------------------------");


            //To get  3 titles after the first two and display
            Console.WriteLine("Printing three titles after the first two");
            var threeTitle = (from title in xml.Descendants("title")
                              select title.Value).Skip(2).Take(3);

            foreach (var title in threeTitle) { Console.WriteLine(title); }
            Console.WriteLine("---------------------------------------------");

            //print the first title
            Console.WriteLine("Printing first titles ");
            var Title = (from title in xml.Descendants("title")
                        select title.Value).FirstOrDefault();

            foreach (var title in Title) { Console.WriteLine(title); }
            Console.WriteLine("---------------------------------------------");

            //print the last title
            Console.WriteLine("Printing first titles ");
            var lastTitle = (from title in xml.Descendants("title")
                         select title.Value).Last();

            foreach (var title in lastTitle) { Console.WriteLine(title); }
            Console.WriteLine("---------------------------------------------");



            //When ever we want to query and print multiple columns , we need to create the variable as Anpnymous type and "select" as "new" and instantiate the object within the { .... }
            //get all title and author belonging to Computer genre
            Console.WriteLine("Printing the title and author for the Computer genre ");
            var titleAndAuthor = from book in xml.Descendants("book")
                                 where book?.Element("genre").Value == "Computer"
                                 select new
                                 {
                                     Title = book?.Element("title")?.Value,
                                     Author = book?.Element("author")?.Value,
                                     Genre = book?.Element("genre")?.Value
                                 };

            foreach (var item in titleAndAuthor)
            {
                Console.WriteLine("Title: " + item.Title + ", Author: " + item.Author + ", Genre: "+item.Genre);
            }
            Console.WriteLine("---------------------------------------------");


            Console.WriteLine("Printing the process name and memory size from the Process class ");
            var plist = from p in Process.GetProcesses()
                        select new
                        {
                            Name = p.ProcessName,
                            Mem = p.WorkingSet64
                        };

            foreach(var item in plist)
            {
                Console.WriteLine("Name: " + item.Name + " \t Memory Size: " + item.Mem  ) ;
            }
            Console.WriteLine("---------------------------------------------");

            //if we want to print the output as an XML file
            XElement element = new XElement
                ("Processes", //parent tag
                from p in Process.GetProcesses()

                //This part is to loop the creation of the <process> child tag
                select new XElement("Process", 
                        new XElement("Name", p.ProcessName), //child of process
                        new XElement("Memory" , p.WorkingSet64) // child of process
                )
                );

            element.Save("Output.xml");

        }
    }
}
