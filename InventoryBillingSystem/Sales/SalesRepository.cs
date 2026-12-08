using InventoryBillingSystem.Billing;
using System.Collections.Generic;

namespace InventoryBillingSystem.Sales
{
    internal class SalesRepository
    {
        private BillingRepository billingRepository =
            new BillingRepository();

        public List<BillingModel> GetAllSales()
        {
            return billingRepository.LoadBills();
        }
    }
}