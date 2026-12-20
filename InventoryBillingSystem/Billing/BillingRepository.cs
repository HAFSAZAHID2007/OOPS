using InventoryBillingSystem.Product;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryBillingSystem.Billing
{
    public class BillingRepository
    {
 
            string connectionString =
                @"Server=(local)\SQLEXPRESS01;Database=InventoryBillingDB;Trusted_Connection=True;TrustServerCertificate=True;";

            public bool SaveBill(BillingModel bill, out string message)
            {
                message = "";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Save bill information
                    string billQuery = @"
                    INSERT INTO Bills
                    (CustomerName, CustomerMobile, PaymentType,
                     Discount, DiscountAmount, FinalTotal)
                    VALUES
                    (@CustomerName, @CustomerMobile, @PaymentType,
                     @Discount, @DiscountAmount, @FinalTotal);

                    SELECT SCOPE_IDENTITY();";

                    SqlCommand cmd = new SqlCommand(billQuery, con);

                    cmd.Parameters.AddWithValue("@CustomerName", bill.CustomerName);
                    cmd.Parameters.AddWithValue("@CustomerMobile", bill.CustomerMobile);
                    cmd.Parameters.AddWithValue("@PaymentType", bill.PaymentType);
                    cmd.Parameters.AddWithValue("@Discount", bill.Discount);
                    cmd.Parameters.AddWithValue("@DiscountAmount", bill.DiscountAmount);
                    cmd.Parameters.AddWithValue("@FinalTotal", bill.FinalTotal);

                    int billId = Convert.ToInt32(cmd.ExecuteScalar());

                    // Save each product in BillDetails
                    for (int i = 0; i < bill.ProductIds.Count; i++)
                    {
                        int productId = bill.ProductIds[i];
                        int quantity = bill.ProductQuantities[i];

                        // Check and decrease stock
                        string stockQuery = @"
                        UPDATE Products
                        SET ProductQty = ProductQty - @Quantity
                        WHERE ProductId = @ProductId
                        AND ProductQty >= @Quantity";

                        SqlCommand stockCmd = new SqlCommand(stockQuery, con);

                        stockCmd.Parameters.AddWithValue("@Quantity", quantity);
                        stockCmd.Parameters.AddWithValue("@ProductId", productId);

                        int result = stockCmd.ExecuteNonQuery();

                        if (result == 0)
                        {
                            message = "Not enough stock available.";
                            return false;
                        }

                        // Save bill product details
                        string detailQuery = @"
                        INSERT INTO BillDetails
                        (BillId, ProductId, ProductName, Quantity, Price, Total)
                        VALUES
                        (@BillId, @ProductId, @ProductName,
                         @Quantity, @Price, @Total)";

                        SqlCommand detailCmd = new SqlCommand(detailQuery, con);

                        detailCmd.Parameters.AddWithValue("@BillId", billId);
                        detailCmd.Parameters.AddWithValue("@ProductId", productId);
                        detailCmd.Parameters.AddWithValue("@ProductName", bill.ProductNames[i]);
                        detailCmd.Parameters.AddWithValue("@Quantity", quantity);
                        detailCmd.Parameters.AddWithValue("@Price", bill.ProductPrices[i]);
                        detailCmd.Parameters.AddWithValue("@Total", bill.ProductTotals[i]);

                        detailCmd.ExecuteNonQuery();
                    }

                    bill.BillId = billId;
                    message = "Bill saved successfully!";
                    return true;
                }
            }

            public List<BillingModel> LoadBills()
            {
                List<BillingModel> bills = new List<BillingModel>();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = "SELECT * FROM Bills ORDER BY BillId DESC";

                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        BillingModel bill = new BillingModel();

                        bill.BillId = Convert.ToInt32(reader["BillId"]);
                        bill.CustomerName = reader["CustomerName"].ToString();
                        bill.CustomerMobile = reader["CustomerMobile"].ToString();
                        bill.PaymentType = reader["PaymentType"].ToString();
                        bill.Discount = Convert.ToDecimal(reader["Discount"]);
                        bill.DiscountAmount = Convert.ToDecimal(reader["DiscountAmount"]);
                        bill.FinalTotal = Convert.ToDecimal(reader["FinalTotal"]);

                        bills.Add(bill);
                    }

                    reader.Close();

                    // Load products for each bill
                    foreach (BillingModel bill in bills)
                    {
                        string detailQuery =
                            "SELECT * FROM BillDetails WHERE BillId = @BillId";

                        SqlCommand detailCmd = new SqlCommand(detailQuery, con);
                        detailCmd.Parameters.AddWithValue("@BillId", bill.BillId);

                        SqlDataReader detailReader = detailCmd.ExecuteReader();

                        while (detailReader.Read())
                        {
                            if (detailReader["ProductId"] == DBNull.Value)
                                bill.ProductIds.Add(0);
                            else
                                bill.ProductIds.Add(Convert.ToInt32(detailReader["ProductId"]));

                            bill.ProductNames.Add(detailReader["ProductName"].ToString());
                            bill.ProductQuantities.Add(Convert.ToInt32(detailReader["Quantity"]));
                            bill.ProductPrices.Add(Convert.ToInt32(detailReader["Price"]));
                            bill.ProductTotals.Add(Convert.ToInt32(detailReader["Total"]));

                            bill.Subtotal += Convert.ToDecimal(detailReader["Total"]);
                        }

                        detailReader.Close();
                    }
                }

                return bills;
            }
        }
    }

