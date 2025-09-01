namespace CompanyOrders
{
    class Order
    {
        public Customer Customer { get; set; } // Order has 1 customer

        public List<OrderedItem> OrderedItems { get; set;} = new List<OrderedItem>(); // Order has many orderedItems


    }
}
