namespace PointOfSale
{
    public class Sale
    {
        public int Quantity { get; set; }
        public double Discount { get; set; }

        //Sale has 1 SaleItem
        public SaleItem SaleItem { get; set; }
        public Sale() { }
        public Sale(SaleItem item, int quantity, double discount)
        {
            SaleItem = item;
            this.Quantity = quantity;
            this.Discount = discount;
        }
        public SaleItem GetItem()
        { return SaleItem; }

        public double GetDiscount() { return Discount; }
        public int GetQuantity() { return Quantity; }
    }


}
