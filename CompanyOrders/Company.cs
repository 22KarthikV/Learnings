namespace CompanyOrders
{
    class Company
    {

        public List<Item> Items { get; set; } = new List<Item>(); //Company has many Items

        public List<Customer> Customers { get; set; } = new List<Customer>();//Company has many Customer


        public double GetTotalWorthOfOrdersPlaced()
        {
            double totalAmount = 0;

            foreach (var customer in Customers)
            {
                double customerDiscount = 0;

                if (customer is RegCustomer regCustomer)
                {
                    customerDiscount = regCustomer.SplDiscount;
                }

                foreach (var order in customer.Orders)
                {
                    foreach (var orderedItem in order.OrderedItems)
                    {
                        double itemPrice = orderedItem.Item.Rate;
                        double itemTotal = itemPrice * orderedItem.Qty * (1 - customerDiscount);
                        totalAmount += itemTotal;
                    }
                }
            }

            return totalAmount;
        }
    }
}
