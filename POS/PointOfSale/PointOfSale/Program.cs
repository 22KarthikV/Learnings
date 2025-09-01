using Microsoft.VisualBasic;

namespace PointOfSale
{
    internal class Program
    {
        static void Main(string[] args)
        {

            SaleItem item1 = new SaleItem("HardDisk", 5500);
            SaleItem item2 = new SaleItem("Monitor", 7000);
            Sale sale1 = new Sale(item1, 2, 5);

            Sale sale2 = new Sale(item2, 5, 10);


            SaleList list = new SaleList("18-08-2005", "Jennifer");
            list.Sales.Add(sale1);
            list.Sales.Add(sale2);
            List<SaleList> list2 = null;
            list2.Add(list);
            BillingSystem sys = new BillingSystem();

            sys.GenerateBill(list2);

        }
    }


}
