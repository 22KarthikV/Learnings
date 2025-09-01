using ContactManagement.DataAccess;
using System.Data.SqlClient;
using System.Globalization;


namespace ContactManagerApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Create a object of the Contact Class
            Contact c = new Contact();

            //UI code
            Console.WriteLine("Enter the Contact Name");
            c.Name = Console.ReadLine();
            Console.WriteLine("Enter the Contact Mobile Number");
            c.Mobile = Console.ReadLine();
            Console.WriteLine("Enter the Contact Email");
            c.Mail = Console.ReadLine();
            Console.WriteLine("Enter the Contact Loaction");
            c.Location = Console.ReadLine();

            //Connecting the UI with the backend repo
            
            IContactsRepository repo = new ContactsDBRepository();//Decide where we want to dump the data ie DB or File
            repo.Create(c);
            Console.WriteLine("Created");
        }
    }
}
