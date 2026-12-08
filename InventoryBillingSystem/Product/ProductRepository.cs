using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Microsoft.Data.SqlClient;
namespace InventoryBillingSystem.Product
{
    public class ProductRepository
    {

        private readonly string connectionString =
        @"Server=(local)\SQLEXPRESS01;Database=InventoryBillingDB;Trusted_Connection=True;TrustServerCertificate=True;";


        //Add Products
        public void AddProduct(ProductModel product)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "Insert into Products(ProductName,ProductPrice,ProductQty,ProductCtg) Values(@Name,@Price,@Qty,@Category)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name",product.ProductName);
                cmd.Parameters.AddWithValue("@Price", product.ProductPrice);
                cmd.Parameters.AddWithValue("@Qty", product.ProductQty);
                cmd.Parameters.AddWithValue("@Category", product.ProductCtg);
                conn.Open();
                cmd.ExecuteNonQuery();

            }

        }

       //Update Product
        public bool UpdateProduct(ProductModel product)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "Update Products set ProductName = @Name, ProductPrice = @Price , ProductQty=@Qty,ProductCtg = @Category where ProductId = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", product.ProductId);
                cmd.Parameters.AddWithValue("@Name", product.ProductName);
                cmd.Parameters.AddWithValue("@Price", product.ProductPrice);
                cmd.Parameters.AddWithValue("@Qty", product.ProductQty);
                cmd.Parameters.AddWithValue("@Category", product.ProductCtg);
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }

        }

        //Delete Product 
        public bool  DeleteProduct(int productId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "Delete from Products where ProductId = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", productId);
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }

        }


     //View code 
     public List<ProductModel> GetAllProducts()
        {
            List<ProductModel> products = new List<ProductModel>();
            using (SqlConnection conn = new SqlConnection(connectionString)) 
            {
                string query = "Select * from Products";
                SqlCommand cmd = new SqlCommand(query,conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ProductModel product = new ProductModel();
                    product.ProductId= Convert.ToInt32(reader["ProductId"]);

                    product.ProductName=reader["ProductName"].ToString();
                    product.ProductPrice = Convert.ToInt32(reader["ProductPrice"]);
                    product.ProductQty = Convert.ToInt32(reader["ProductQty"]);
                    product.ProductCtg = reader["ProductCtg"].ToString();
                    products.Add(product);

                }
                reader.Close();
            }
            return products;
        }
        //Search product 



        public ProductModel SearchProduct(string productName)
        {
            List<ProductModel> products = new List<ProductModel>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                ProductModel product = null;

                string query = "select ProductId,ProductName,ProductPrice,ProductQty,ProductCtg from Products where ProductName = @Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", productName);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                     product = new ProductModel();
                    product.ProductId = Convert.ToInt32(reader["ProductId"]);

                    product.ProductName = reader["ProductName"].ToString();
                    product.ProductPrice = Convert.ToInt32(reader["ProductPrice"]);
                    product.ProductQty = Convert.ToInt32(reader["ProductQty"]);
                    product.ProductCtg = reader["ProductCtg"].ToString();
                    

                }
                return product;
            }
         
           
        }


    }
}