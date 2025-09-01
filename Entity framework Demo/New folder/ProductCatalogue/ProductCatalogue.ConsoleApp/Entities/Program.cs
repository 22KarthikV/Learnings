using ProductCatalogue.ConsoleApp.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace ProductCatalogue.ConsoleApp.Entities
{
    public class Program
    {
        static void Main(string[] args)
        {
            //Manage Products (CRUD)

            //UpdateCountryName();

        }

        private static void UpdateCountryName()
        {
            //Update the brand name and Product name
            ProductsDBContext db = new ProductsDBContext();
            /*var UpdateBrand = (from p in db.Products
                              where p.Brand == "Apple" && p.ProductID == 6
                              select p).FirstOrDefault();*/
            var UpdateBrand = db.Products.Find(6);
            UpdateBrand.Country = "Korea";
            
            db.SaveChanges();
            Console.WriteLine("The Country Name has been updated");
        }

        private static void Update()
        {
            //Update the product details
            ProductsDBContext db = new ProductsDBContext();
            ProductsDBContext db1 = new ProductsDBContext();
            
            /* ProductsDBContext db = new ProductsDBContext();
             var ProdToUpdate = (from p in db.Products
                                where p.ProductID == 1
                                select p).FirstOrDefault();*/

            //Dont use the above method as it is slow

            //Use this instead when ever search by primary key.
            var ProdToUpdate = db.Products.Find(2);
            var Prod1ToUpdate = db1.Products.Find(6);
            ProdToUpdate.Country = "India";
            Prod1ToUpdate.Country = "China";
            db.SaveChanges();
            db1.SaveChanges();
            Console.WriteLine("Updated to database");
        }

        private static void Delete()
        {
            //Delete Product/s by ID
            //we have to get the Id from the internal Memory and not from the Database
            ProductsDBContext db = new ProductsDBContext();
            /*
                        var ProdToDelete = from p in db.Products
                                           where p.ProductID == 1
                                           select p;*/
            //This prodtodelete return the type IQueryable
            //Tp delete just one , since ID is unique
            var ProdToDelete = (from p in db.Products
                                where p.ProductID == 4
                                select p).FirstOrDefault();

            if (ProdToDelete != null)
            {
                db.Products.Remove(ProdToDelete);//Remove the object from memory  
                db.SaveChanges(); //uodate the database
            }



            //To remove the values from the database
            /*Console.WriteLine("To remove the database, press any key ");
            Console.ReadLine();
            db.Products.Remove(p);
            Console.WriteLine("Saved to the database");
            db.SaveChanges(); //transfers the product now to the database
            Console.ReadLine();*/

        }

        private static void Read()
        {
            //Get all products and display , we need to use Linq to SQL
            ProductsDBContext db = new ProductsDBContext();

            var prod = from p in db.Products
                       select p;
            foreach (var item in prod)
            {
                Console.WriteLine(item.Name);
            }
        }

        private static void Add() 
        {

            //Add new products - write oo code
            Product p = new Product { Name = "IPhone 15 256Gb", Price = 89999 , Brand = "Apple", Country = "India"};

            //Interact with the context class by creating the instance 
            ProductsDBContext db = new ProductsDBContext();
            db.Products.Add(p); //the product is now added to the collections od Dbset<>
            db.SaveChanges();
            Console.WriteLine("Saved to the database");
        }   

    }
}
