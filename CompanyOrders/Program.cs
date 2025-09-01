namespace CompanyOrders
{
    public class Program
    {
        static void Main(string[] args)
        {
            //creating object of company
            Company company = new Company();

            //creating object of item
            Item laptop = new Item
            {
                Desc = "laptop",
                Rate = 1000.0
            };

            Item keyboard = new Item
            {
                Desc = "Keyboard",
                Rate = 50.0
            };

            //adding the items to the list od items in company
            company.Items.Add(laptop);
            company.Items.Add(keyboard);


            //creating Regular customer object
            Customer regularCustomer = new Customer();

            //creating Registered customer object
            RegCustomer registeredCustomer = new RegCustomer
            {
                SplDiscount = 0.1
            };

            //adding the customers to the list of customers in company
            company.Customers.Add(registeredCustomer);
            company.Customers.Add(regularCustomer);

            //creating the order objects
            Order regularOrder = new Order();

   
            regularOrder.OrderedItems.Add(new OrderedItem
            {
                Item = laptop,Qty=1
            }
            );
            regularOrder.OrderedItems.Add(new OrderedItem
            {


                Item = keyboard,
                Qty = 2
            });

            regularCustomer.Orders.Add(regularOrder);

            Order registeredOrder = new Order();
            registeredOrder.OrderedItems.Add(new OrderedItem
            {
                Item = laptop,
                Qty = 1
            }
            );
            registeredOrder.OrderedItems.Add(new OrderedItem
            {


                Item = keyboard,
                Qty = 1
            });

            registeredCustomer.Orders.Add(registeredOrder);


            Console.WriteLine("Total worth of orders placed : "+ company.GetTotalWorthOfOrdersPlaced().ToString("F2"));

            Console.WriteLine("Registered customer discount: " + (registeredCustomer.GetSplDiscount() * 100) + "%");

            Console.WriteLine("\nOrder Details:");
            foreach (Customer customer in company.Customers)
            {
                Console.WriteLine(customer is RegCustomer ? "Registered Customer:" : "Regular Customer:");
                foreach (Order order in customer.Orders)
                {
                    Console.WriteLine("  Order:");
                    foreach (OrderedItem item in order.OrderedItems)
                    {
                        double itemPrice = item.Item.Rate;
                        if (customer is RegCustomer regCustomer)
                        {
                            itemPrice *= (1 - regCustomer.SplDiscount);
                        }
                        Console.WriteLine($"    {item.Item.Desc}: Quantity {item.Qty}, Price {itemPrice:F2}");
                    }
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}
