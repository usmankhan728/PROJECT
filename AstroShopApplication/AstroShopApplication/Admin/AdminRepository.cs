using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.IO;

namespace AstroShopApplication.Admin
{
    internal class AdminRepository
    {
        /*private readonly string filePath = "products.txt";*/
        private readonly string connectionString = @"Server=DESKTOP-P1T2868;Database=shop;Trusted_Connection=True;TrustServerCertificate=True;";

        //file handling

        /*public List<AdminModel> FetchProducts()
        {
            List<AdminModel> list = new List<AdminModel>();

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

                            list.Add(new AdminModel(name, price, warranty, discount, delivery));
                        }
                    }
                }
            }

            return list;
        }

        public void SaveProducts(List<AdminModel> list)
        {
            using (StreamWriter sw = new StreamWriter(filePath, false))
            {
                foreach (var p in list)
                {
                    sw.WriteLine(p.name + "\t" + p.price + "\t" + p.warranty + "\t" + p.discount + "\t" + p.deliveryCharges);
                }
            }
        }*/

        //database connection//

        public List<AdminModel> FetchProductsFromDb()
        {
            List<AdminModel> list = new List<AdminModel>();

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
                            string name = reader["name"] == DBNull.Value ? string.Empty : reader["name"].ToString().Trim();
                            decimal price = reader["price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["price"]);
                            int warranty = reader["warranty"] == DBNull.Value ? 0 : Convert.ToInt32(reader["warranty"]);
                            decimal discount = reader["discount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["discount"]);
                            decimal delivery = reader["deliverycharges"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["deliverycharges"]);

                            list.Add(new AdminModel(name, price, warranty, discount, delivery));
                        }
                    }
                }
            }

            return list;
        }

        public void InsertProductToDb(AdminModel p)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO dbo.items (name, price, warranty, discount, deliverycharges)
                                 VALUES (@name, @price, @warranty, @discount, @deliverycharges)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name", p.name);
                    cmd.Parameters.AddWithValue("@price", p.price);
                    cmd.Parameters.AddWithValue("@warranty", p.warranty);
                    cmd.Parameters.AddWithValue("@discount", p.discount);
                    cmd.Parameters.AddWithValue("@deliverycharges", p.deliveryCharges);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void SaveProductsToDb(List<AdminModel> list)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlCommand clearCmd = new SqlCommand("DELETE FROM dbo.items", con))
                {
                    clearCmd.ExecuteNonQuery();
                }

                string query = @"INSERT INTO dbo.items (name, price, warranty, discount, deliverycharges)
                                 VALUES (@name, @price, @warranty, @discount, @deliverycharges)";

                foreach (var p in list)
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", p.name);
                        cmd.Parameters.AddWithValue("@price", p.price);
                        cmd.Parameters.AddWithValue("@warranty", p.warranty);
                        cmd.Parameters.AddWithValue("@discount", p.discount);
                        cmd.Parameters.AddWithValue("@deliverycharges", p.deliveryCharges);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}