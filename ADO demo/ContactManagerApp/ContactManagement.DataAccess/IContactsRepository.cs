using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManagement.DataAccess
{
    //Interfaces says What To Do
    public interface IContactsRepository
    {
        void Create(Contact contact);
        void Delete(int contactId);

        void Update(Contact contact);

        List<Contact> GetAll();
        Contact GetContact(int contactId);

        List<Contact> GetByLocation(string location);
    }
}
