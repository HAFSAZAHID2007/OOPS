using InventoryBillingSystem.Product;
using System;
using System.Collections.Generic;

namespace InventoryBillingSystem.Billing
{
    public class BillingService
    {
        private List<BillingModel> bills;
        private BillingRepository repository;
        private ProductService productService;

        public BillingService()
        {
            bills = new List<BillingModel>();

            repository = new BillingRepository();
            productService = new ProductService();

            bills = repository.LoadBills();
        }

        // Create New Bill
        public BillingModel CreateBill(
            string customerName,
            string customerMobile,
            string paymentType)
        {
            BillingModel bill = new BillingModel();

            bill.CustomerName = customerName;
            bill.CustomerMobile = customerMobile;
            bill.PaymentType = paymentType;

            return bill;
        }

        // Add Product To Bill
        public bool AddItemToBill(
            BillingModel bill,
            int productId,
            int quantity,
            out string message)
        {
            message = "";

            if (quantity <= 0)
            {
                message = "Please enter valid quantity.";
                return false;
            }

            ProductModel selectedProduct = null;

            foreach (ProductModel product in productService.ViewProducts())
            {
                if (product.ProductId == productId)
                {
                    selectedProduct = product;
                    break;
                }
            }

            if (selectedProduct == null)
            {
                message = "Product not found.";
                return false;
            }

            // Check Quantity Already Added To Current Bill
            int alreadyAdded = 0;

            for (int i = 0; i < bill.ProductIds.Count; i++)
            {
                if (bill.ProductIds[i] == productId)
                {
                    alreadyAdded += bill.ProductQuantities[i];
                }
            }

            if (alreadyAdded + quantity > selectedProduct.ProductQty)
            {
                message = "Not enough stock available.";
                return false;
            }

            // Add Product To Bill
            bill.ProductIds.Add(selectedProduct.ProductId);
            bill.ProductNames.Add(selectedProduct.ProductName);
            bill.ProductQuantities.Add(quantity);
            bill.ProductPrices.Add(selectedProduct.ProductPrice);

            int total = selectedProduct.ProductPrice * quantity;

            bill.ProductTotals.Add(total);

            CalculateTotals(bill);

            message = "Product added successfully.";
            return true;
        }

        // Remove Product From Bill
        public bool RemoveItemFromBill(
            BillingModel bill, int index)
        {
            if (index < 0 || index >= bill.ProductIds.Count)
            {
                return false;
            }

            bill.ProductIds.RemoveAt(index);
            bill.ProductNames.RemoveAt(index);
            bill.ProductQuantities.RemoveAt(index);
            bill.ProductPrices.RemoveAt(index);
            bill.ProductTotals.RemoveAt(index);

            CalculateTotals(bill);

            return true;
        }

        // Calculate Discount
        public bool CalculateDiscount(
            BillingModel bill, decimal discount)
        {
            if (discount < 0 || discount > 100)
            {
                return false;
            }

            bill.Discount = discount;

            CalculateTotals(bill);

            return true;
        }

        // Calculate Subtotal And Final Total
        public void CalculateTotals(BillingModel bill)
        {
            bill.Subtotal = 0;

            foreach (int total in bill.ProductTotals)
            {
                bill.Subtotal += total;
            }

            bill.DiscountAmount =
                bill.Subtotal * bill.Discount / 100;

            bill.FinalTotal =
                bill.Subtotal - bill.DiscountAmount;
        }

        // Save Bill In Database
        public bool SaveBill(
            BillingModel bill, out string message)
        {
            if (bill.CustomerName == "")
            {
                message = "Please enter customer name.";
                return false;
            }

            if (bill.ProductIds.Count == 0)
            {
                message = "Please add products to bill.";
                return false;
            }

            CalculateTotals(bill);

            bool result = repository.SaveBill(bill, out message);

            if (result)
            {
                bills.Add(bill);
            }

            return result;
        }

        // Get All Saved Bills
        public List<BillingModel> GetAllBills()
        {
            return bills;
        }
    }
}