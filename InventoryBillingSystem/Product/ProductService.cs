using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Schema;

namespace InventoryBillingSystem.Product
{
    internal class ProductService
    {
        
        private ProductRepository repository = new ProductRepository();

      
        public bool AddProduct(ProductModel product)
        {
           if(product == null)
            {
                return false;
            }
           if(
                product.ProductName == "" || product.ProductCtg == "" || product.ProductPrice <= 0 ||product.ProductQty<= 0)
            {
                return false;
            }
           repository.AddProduct(product);
            return true;
        }
         

        public List<ProductModel> ViewProducts()
        {
            return repository.GetAllProducts();
        }

       
        public ProductModel SearchProduct(string productName)
        {

            if (productName == "")
            {
                return null; 
            }
            return repository.SearchProduct(productName);
        }

        // Update product price and quantity
        public bool UpdateProduct(ProductModel updatedProduct)
        {
            if (updatedProduct == null )
            {
                return false;
            }
            if (updatedProduct.ProductId <= 0 || updatedProduct.ProductName == "" || updatedProduct.ProductPrice <= 0 || updatedProduct.ProductQty < 0 || updatedProduct.ProductCtg == "")
            {
                return false;
            }
           return repository.UpdateProduct(updatedProduct);
        }
 
        public bool UpdateStock(int productId, int quantityChange)
        {
            List<ProductModel> products = repository.GetAllProducts();
            ProductModel product = null;
            foreach (ProductModel p in products)
            {
                if(p.ProductId == productId)
                {
                    product  = p;
                    break;
                }
            }

            if (product == null)
            {
                return false;
            }

            int newQty = product.ProductQty + quantityChange;

            if (newQty < 0)
            {
                return false;
            }

            product.ProductQty = newQty;
            return repository.UpdateProduct(product);

         
        }

        // Delete product
        public bool DeleteProduct(int productId)
        {
           

            if (productId <= 0)
            {
                return false;
            }
            return repository.DeleteProduct(productId);
        }
        //NameSearch


        //public List<ProductModel> NameSearch(char n)
        //{
        //    List < ProductModel> result = new List<ProductModel>();
        //    foreach(ProductModel product in products)
        //    {
        //        for( int i = 0;int < product.ProductName.Length;i++)
        //            if (product.ProductName[i] == n)
        //        {
        //                 result.Add(product);
        //        }
        //    }
        //    return result;

        //}
        ////Numeric Range
        //public List<ProductModel> NumericRange(int  max, int  min) 
        //{ 
        //    List <ProductModel> range = new List<ProductModel>();
        //    foreach (ProductModel product in products)
        //    {
        //        if(product.ProductPrice > min &&  product.ProductPrice < max )
        //        {
        //            range.Add(product);
        //        }
        //        return range;
        //    }
        //}
        //public  List<ProductModel> CategoryMatch(string c ) {
        //    List<ProductModel> CtgFilter = new List<ProductModel>();

        //    foreach (ProductModel product in products)
        //    {
        //        for(int i = 0; i < product.ProductCategory.Length; i++) { }
        //       if(product.ProductCategory[i] == c)
        //        {
        //            CtgFilter.Add(product);

        //        }
        //    }


        //}






    }
}