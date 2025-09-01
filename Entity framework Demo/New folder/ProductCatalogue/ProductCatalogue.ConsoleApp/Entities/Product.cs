using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductCatalogue.ConsoleApp.Entities
{
    [Table ("Tbl_Products")]
    public class Product
    {
        //[Key] Makes it as a foriegn key
        public int ProductID { get; set; } //Primary key , this is mandatory while creating the Entity class

        //[Required] //Makes this column as mandatory
        //[MaxLength(100)] //Specifies the name length to 100 rather than MAX by default
        public string Name { get; set; }

        //[Range(1000,200000)]
        //[Column("Rate")] //Change the name as rate in the table
        public int Price { get; set; }


        //public string? Brand { get; set; } // ? makes it optional
        public string? Brand { get; set; }

        public string Country { get; set; }

    }
}
