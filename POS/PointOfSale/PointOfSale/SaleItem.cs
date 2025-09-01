namespace PointOfSale
{
    public class SaleItem
    {
        public double Rate { get; set; }
        public string Des { get; set; }
        public SaleItem() { }
        public SaleItem(string des, double rate)
        {
            this.Rate = rate;
            this.Des = des;
        }
        public string GetDesc()
        { return this.Des; }

        public double GetRate() { return this.Rate; }
    }


}
