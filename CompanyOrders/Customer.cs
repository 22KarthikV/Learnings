namespace CompanyOrders
{
    class Customer
    {
        public List<Order> Orders { get; set; } = new List<Order>(); // Customer has many orders
    }
}
