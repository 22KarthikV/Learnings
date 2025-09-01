using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManagement.DataAccess
{
    /// <summary>
    /// Entity class for transfering data from one layer to other layer
    /// </summary>
    public class Contact
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Mail { get; set; }
        public string Location { get; set; }


    }
}
