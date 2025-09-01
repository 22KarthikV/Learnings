using System.Xml.Serialization;

namespace FileIODemo1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Write();
            Read();

        }

        private static void Read()
        {
            StreamReader sr = new StreamReader("Test.txt"); //file must exist

            //We can also read any file
            StreamReader sr1 = new StreamReader("..\\..\\..\\program.cs");

            //To read the file line by line
            string line;
            while (!sr1.EndOfStream)
            {
                line = sr1.ReadLine();
                Console.WriteLine(line);
            }
            //To read all lines at once

            /*string allLines = sr1.ReadToEnd();   
            Console.WriteLine(allLines);*/
            sr.Close();
        }

        private static void Write()
        {
            //Write some data into file

            string data;
            Console.WriteLine("Enter some data :");
            data = Console.ReadLine();

            //Create a pipeline that connects the object and the file

            //This way the file data will be overwritte, therefore we have to appendbool as true.
            //StreamWriter sw = new StreamWriter("Test.txt"); // file will be created in the current file output folder

            //to save the old data, we need to set true
            StreamWriter sw = new StreamWriter("Test.txt", true);

            try
            {
                sw.WriteLine(data); //stream is used to write

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                sw.Close();
            }

            //We have to compulsorily close the stream , therefore best practice is to keep it in finally block


            //This way the file data will be overwritte, therefore we have to appendbool as true.
        }
    }
}
