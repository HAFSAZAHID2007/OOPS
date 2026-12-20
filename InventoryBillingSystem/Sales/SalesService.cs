using InventoryBillingSystem.Billing;
using System.Collections.Generic;

namespace InventoryBillingSystem.Sales
{
    internal class SalesService
    {
        private SalesRepository repository =
            new SalesRepository();

        private List<BillingModel> sales =
            new List<BillingModel>();

        // Load all saved bills
        public List<BillingModel> GetAllSales()
        {
            sales = repository.GetAllSales();

            return sales;
        }

        // Calculate total sales
        public decimal GetTotalSales()
        {
            decimal totalSales = 0;

            foreach (BillingModel bill in sales)
            {
                totalSales += bill.FinalTotal;
            }

            return totalSales;
        }

        // Count total bills
        public int GetTotalBills()
        {
            return sales.Count;
        }

        // Search by Bill ID, Customer Name or Mobile
        public List<BillingModel> SearchSales(string search)
        {
            List<BillingModel> result =
                new List<BillingModel>();

            foreach (BillingModel bill in sales)
            {
                if (bill.CustomerName.ToLower().Contains(search.ToLower()) ||
                    bill.BillId.ToString().Contains(search) ||
                    bill.CustomerMobile.ToLower().Contains(search.ToLower()))
                {
                    result.Add(bill);
                }
            }

            return result;
        }
    }
}