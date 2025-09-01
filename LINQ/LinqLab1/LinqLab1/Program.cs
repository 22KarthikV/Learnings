using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LinqLab1
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Product> products = ProductsDB.GetProducts();



            //1. List all products whose price in between 50K to 80K
            /*Console.WriteLine("All products whose price in between 50K to 80K");
            var prodPrice = from price in products
                            where price.Price >= 50000 && price.Price <= 80000
                            select price.Name;

            foreach (var product in prodPrice) { Console.WriteLine(product); }
            Console.WriteLine("---------------------------------------------------------");*/


            //2. Extract all products belongs to Laptops catagory
            /*Console.WriteLine("All products belonging to Laptops catagory");
            var cat = from category in products
                      where category.Catagory.Name == "Laptops"
                      select category.Name;
            foreach (var product in cat) { Console.WriteLine(product); }
            Console.WriteLine("---------------------------------------------------------");
*/
            //3. Extract/Show Product Name and Catagory Name only
            /*Console.WriteLine("Displaying only the Product name and category name");
            var name = from names in products

                      select new
                      {
                          catName =names.Catagory.Name,
                          prodName = names.Name 

        };   
            foreach (var product in name) { Console.WriteLine("Category name: "+ product.catName + ", Product Name: " + product.prodName); }
            Console.WriteLine("---------------------------------------------------------");*/

            //4. Show the costliest product name 
            /* Console.WriteLine("Displaying the costliest product name ");
             var  costlyName = from prod in products
                               orderby prod.Price descending

                              select prod;
             var queryCost = costlyName.FirstOrDefault();

             Console.WriteLine(queryCost.Name);
             Console.WriteLine("---------------------------------------------------------");*/




            //5. Show the cheepest product name and its price
            /*Console.WriteLine("Displaying the cheapest product name ");
            var costlyName = from prod in products
                             orderby prod.Price 

                             select prod;
            var queryCost = costlyName.FirstOrDefault();

            Console.WriteLine(queryCost.Name);
            Console.WriteLine("---------------------------------------------------------");
*/

            //6. Show the 2nd and 3rd product details
            /* Console.WriteLine("Displaying the second and third product details ");
             var query = (from prod in products
                               select prod).Skip(1).Take(2);

             foreach (var product in query)
             {
                 Console.WriteLine($"Product ID: {product.ProductID}");
                 Console.WriteLine($"Name: {product.Name}");
                 Console.WriteLine($"Price: {product.Price}");
                 Console.WriteLine($"Category: {product.Catagory.Name}");
                 Console.WriteLine();
             }
             Console.WriteLine("---------------------------------------------------------");*/

            //7. List all products in assending order of their price
            /*Console.WriteLine("Displaying all products in assending order of their price ");
            var query = from prod in products
                             orderby prod.Price
                             select prod;
            foreach (var product in query)
            {
                Console.WriteLine($"Product ID: {product.ProductID}");
                Console.WriteLine($"Name: {product.Name}");
                Console.WriteLine($"Price: {product.Price}");
                Console.WriteLine($"Category: {product.Catagory.Name}");
                Console.WriteLine();
            }
            Console.WriteLine("---------------------------------------------------------");*/


            //8. Count the no. of products belong to Tablets
            /*Console.WriteLine("Displaying the no. of products belong to Tablets");
            var query = (from prod in products
                         where prod.Catagory.Name == "Tablets"
                         select prod).ToList();
            Console.WriteLine("The no. of products belong to Tablets: "+ query.Count() );
            

            Console.WriteLine("---------------------------------------------------------");*/

            //9. Show which catagory has costly product
            /*Console.Write("Displaying the costliest product category: ");
            var costlyName = from prod in products
                             orderby prod.Price descending

                             select prod;
            var queryCost = costlyName.FirstOrDefault();

            Console.WriteLine(queryCost.Catagory.Name);
            Console.WriteLine("---------------------------------------------------------");*/

            //10. Show which catagory has less products
            /*Console.WriteLine("Displaying the Category that has less products");
            var query = (from p in products
                        group p by p.Catagory into g
                        orderby g.Count() ascending
                        select g.Key).FirstOrDefault();

            if (query != null)
            {
                Console.WriteLine($"Category with the fewest products: {query.Name}");
            }
            else
            {
                Console.WriteLine("No categories found.");
            }


            Console.WriteLine("---------------------------------------------------------");*/

            //11. Extract the Product Details based on the catagory and show as below
            /*
                            Laptops
                            Dell XPS 13
                            HP 430

                            Mobiles
                            IPhone 6

                            Galaxy S6
                            Tablets
                            IPad Pro*/


            /*var query = from p in products
                        group p by p.Catagory into g
                        select new
                        {
                            ProdCat = g.Key,
                            ProdName = g.ToList()
                        };
            foreach (var group in query)
            {
                Console.WriteLine(group.ProdCat.Name); // Print category name

                foreach (var product in group.ProdName)
                {
                    Console.WriteLine(product.Name); // Print product names
                }

                Console.WriteLine(); // Print an empty line for separation
            }*/




            //12. Extract the Product count based on the catagory and show as below

            /*  Laptops : 2
              Mobiles: 2
              Tablets: 1*/

            var query = from p in products
                        group p by p.Catagory into g
                        select new
                        {
                            prodCat = g.Key,
                            prodCount = g.Count()
                        };

            foreach (var item in query)
            {
                Console.WriteLine(item.prodCat.Name + ": "+ item.prodCount);
            }

        }

    }
    class ProductsDB
    {
        public static List<Product> GetProducts()
        {
            Catagory cat1 = new Catagory { CatagoryID = 101, Name = "Laptops" };
            Catagory cat2 = new Catagory { CatagoryID = 201, Name = "Mobiles" };
            Catagory cat3 = new Catagory { CatagoryID = 301, Name = "Tablets" };

            Product p1 = new Product { ProductID = 1, Name = "Dell XPS 13", Catagory = cat1, Price = 90000 };
            Product p2 = new Product { ProductID = 2, Name = "HP 430", Catagory = cat1, Price = 50000 };
            Product p3 = new Product { ProductID = 3, Name = "IPhone 6", Catagory = cat2, Price = 80000 };
            Product p4 = new Product { ProductID = 4, Name = "Galaxy S6", Catagory = cat2, Price = 74000 };
            Product p5 = new Product { ProductID = 5, Name = "IPad Pro", Catagory = cat3, Price = 44000 };

            cat1.Products.Add(p1);
            cat1.Products.Add(p2);
            cat2.Products.Add(p3);
            cat2.Products.Add(p4);
            cat3.Products.Add(p5);

            List<Product> products = new List<Product>();
            products.Add(p1);
            products.Add(p2);
            products.Add(p3);
            products.Add(p4);
            products.Add(p5);

            return products;
        }
    }
    class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public Catagory Catagory { get; set; }
    }
    class Catagory
    {
        public int CatagoryID { get; set; }
        public string Name { get; set; }
        public List<Product> Products = new List<Product>();
    }
}




