using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.IO;

namespace AstroShopApplication.Customer
{
    internal class CustomerRepository
    {
        private readonly string filePath = "products.txt";
        private readonly string connectionString = @"Server=DESKTOP-P1T2868;Database=shop;Trusted_Connection=True; TrustServerCertificate=True;";

        //filehandling part//

        /*public List<CustomerModel> FetchCustomerProducts()
        {
            List<CustomerModel> list = new List<CustomerModel>();

            if (File.Exists(filePath))
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (line.Trim() == "")
                        {
                            continue;
                        }

                        string[] parts = line.Split('\t');
                        if (parts.Length >= 5)
                        {
                            string name = parts[0];
                            decimal price = decimal.Parse(parts[1]);
                            int warranty = int.Parse(parts[2]);
                            decimal discount = decimal.Parse(parts[3]);
                            decimal delivery = decimal.Parse(parts[4]);

                            list.Add(new CustomerModel(name, price, warranty, discount, delivery));
                        }
                    }
                }
            }

            return list;
        }
        */

        //database connection//

        public List<CustomerModel> FetchCustomerProductsFromDb()
        {
            List<CustomerModel> list = new List<CustomerModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT name, price, warranty, discount, deliverycharges FROM dbo.items";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader["name"].ToString().Trim();
                            decimal price = (decimal)reader["price"];
                            int warranty = (int)reader["warranty"];
                            decimal discount = (decimal)reader["discount"];
                            decimal delivery = (decimal)reader["deliverycharges"];

                            list.Add(new CustomerModel(name, price, warranty, discount, delivery));
                        }
                    }
                }
            }

            return list;
        }
    }
}