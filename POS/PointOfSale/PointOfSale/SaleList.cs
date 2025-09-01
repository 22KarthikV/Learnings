namespace PointOfSale
{
    public class SaleList
    {
        public string DtSale { get; set; }
        public string CustName { get; set; }

        //SaleList has many Sales
        public List<Sale> Sales { get; set; } = new List<Sale>();
        public SaleList() { }
        public SaleList(string dtSale, string custName)
        {
            DtSale = dtSale;
            CustName = custName;
        }
        public string GetDtSale()
        {
            return DtSale;
        }

        public string GetCustName()
        {
            return CustName;
        }
        


    }


}
