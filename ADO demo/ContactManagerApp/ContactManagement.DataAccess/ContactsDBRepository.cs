using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;
using System.Data.Common;
using System.Data;


namespace ContactManagement.DataAccess
{
    //Says How it should be implemented
    public class ContactsDBRepository : IContactsRepository
    {
        public void Create(Contact contact)
        {
            //variable to hold the provider name
            string dbProvider = ConfigurationManager.ConnectionStrings["default"].ProviderName;

            //Register the provider name with the Client factory
            DbProviderFactories.RegisterFactory(dbProvider, SqlClientFactory.Instance);

            //Creating a factory object
            DbProviderFactory factory = DbProviderFactories.GetFactory(dbProvider);

            //login to database - with code (Open connection with database)

            //creating a connection variable
            IDbConnection conn = factory.CreateConnection();

            //variable to store the connection string
            string connStr = ConfigurationManager.ConnectionStrings["default"].ConnectionString;

            //Establish connetion
            conn.ConnectionString = connStr;

            string sqlInsert = $"insert into contacts values (@name, @mobile, @mail, @location )";//use placeholders by @

            //create a command using the connection
            IDbCommand cmd = conn.CreateCommand();
            IDbDataParameter p1 = cmd.CreateParameter();
            p1.ParameterName = "@name";
            p1.Value = contact.Name;
            cmd.Parameters.Add(p1);
            
            IDbDataParameter p2 = cmd.CreateParameter();
            p2.ParameterName = "@mobile";
            p2.Value = contact.Mobile;
            cmd.Parameters.Add(p2);
            
            IDbDataParameter p3 = cmd.CreateParameter();
            p3.ParameterName = "@mail";
            p3.Value = contact.Mail;
            cmd.Parameters.Add(p3);

            IDbDataParameter p4 = cmd.CreateParameter();
            p4.ParameterName = "@location";
            p4.Value = contact.Location;
            cmd.Parameters.Add(p4);

            //Prepare and send sql insert statement
            /*//sql injection - avoid using this 
            string sqlInsert = $"insert into contacts values ('{contact.Name}', '{contact.Mobile}' , '{contact.Mail} ', '{contact.Location}' )";*/
            //Never directly contactenate the sql command with the variables

            cmd.CommandText = sqlInsert;
            cmd.Connection = conn;
            try
            {
                //connect to the DB server
                conn.Open();
                Console.WriteLine("Connected");


                //Execute the query
                cmd.ExecuteNonQuery();
                Console.WriteLine("Contact inserted");

            }
            finally
            {
                conn.Close(); // should be kept in the finally block
            }
            //Logout - close the connection
            
            Console.WriteLine("Connection closed");
            
        }

        public void Delete(int contactId)
        {
            
        }

        public List<Contact> GetAll()
        {
            throw new NotImplementedException();
        }

        public List<Contact> GetByLocation(string location)
        {
            throw new NotImplementedException();
        }

        public Contact GetContact(int contactId)
        {
            /*string 
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=MyContactsDB;Integrated Security=True;";

            Console.WriteLine("Connected");

            string sqlRetrive = $"select contacts.* from contacts where contacts.Id = {contactId} ";
            SqlCommand cmd = new SqlCommand(sqlRetrive, conn);
            cmd.ExecuteNonQuery();
            conn.Close();
            Console.WriteLine("Connection closed");
*/
            throw new NotImplementedException();

        }

        public void Update(Contact contact)
        {
            throw new NotImplementedException();
        }
    }
}
