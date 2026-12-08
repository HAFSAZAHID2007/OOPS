using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace InventoryBillingSystem.Product
{
    public class ProductModel
    {
        private int productId;
        private string productName;
        private int productPrice;
        private int productQty;
        private string productCtg;
        
        public int ProductId
        {
            get { return productId; }
            set { productId = value; }
        }
        public string ProductName
        {
            get { return productName; }
            set { productName = value; }

        }
        public int ProductPrice
        {
            get
            {
                return productPrice;
            }
            set
            {
                productPrice = value;
            }
        }
        public int ProductQty
        {
            get { return productQty; }

            set { productQty = value; }
        }
        public string ProductCtg
        {
            get { return productCtg; }
            set {  productCtg = value; }
        }
        public ProductModel()
        {

        }
        public ProductModel(string name, int price, int qty,string category) { 
            ProductName = name;
            ProductPrice = price;
            ProductQty = qty;
            ProductCtg = category;
         
        
        }

    }
}
