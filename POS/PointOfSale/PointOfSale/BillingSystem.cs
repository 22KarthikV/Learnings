namespace PointOfSale
{
    public class BillingSystem
    {
        public StdTaxCalculator stdTaxCalculator = new StdTaxCalculator();
        public void GenerateBill(List<SaleList> list)
        {
            foreach (SaleList salelist in list) // foreach sale list in list (parameter)
            {
                double bill = 0;
                foreach (Sale sale in salelist.Sales) // for each sales in the salelist
                {
                    double currbill = (sale.Quantity * sale.SaleItem.Rate); // total price = price * qty
                    double discount = (currbill * (100 - sale.Discount)) / 100; // applying discount
                    bill = currbill - discount; //final bill
                }
                bill = (bill * (100 + stdTaxCalculator.IST + stdTaxCalculator.FedTax)) / 100; //applying tax
                Console.WriteLine($"total bill on {salelist.GetDtSale()} for customer {salelist.CustName} is {bill}");
            }

        }

    }


}
