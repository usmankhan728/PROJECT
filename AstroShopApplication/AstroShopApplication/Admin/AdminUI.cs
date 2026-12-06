using System;
using System.Collections.Generic;

namespace AstroShopApplication.Admin
{
    internal class AdminUI
    {
        private AdminService service = new AdminService();

        public bool AdminLogin()
        {
            Console.Clear();
            Console.Write("Enter Admin Username: ");
            string user = Console.ReadLine();

            Console.Write("Enter Admin Password: ");
            string pass = Console.ReadLine();

            if (user == "usman" && pass == "661")
            {
                return true;
            }

            Console.WriteLine("Invalid login.");
            Console.ReadKey();
            return false;
        }

        public void OpenAdminMenu()
        {
            if (!AdminLogin())
            {
                return;
            }

            int opt = 0;
            while (opt != 6)
            {
                Console.Clear();
                Console.WriteLine("=================================");
                Console.WriteLine("=========== ADMIN MENU ==========");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. View All Products");
                Console.WriteLine("3. Update Product Price");
                Console.WriteLine("4. Remove Product");
                Console.WriteLine("5. View Next 2 Products");
                Console.WriteLine("6. Back");
                Console.WriteLine("=================================");
                Console.Write("Enter option: ");
                opt = int.Parse(Console.ReadLine());

                if (opt == 1)
                {
                    Console.Clear();
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Price: ");
                    decimal price = decimal.Parse(Console.ReadLine());
                    Console.Write("Warranty: ");
                    int warranty = int.Parse(Console.ReadLine());
                    Console.Write("Discount (e.g. 0.1): ");
                    decimal discount = decimal.Parse(Console.ReadLine());
                    Console.Write("Delivery Charges: ");
                    decimal delivery = decimal.Parse(Console.ReadLine());

                    service.AddItem(name, price, warranty, discount, delivery);
                    Console.WriteLine("Product added.");
                    Console.ReadKey();
                }
                else if (opt == 2)
                {
                    Console.Clear();
                    List<AdminModel> list = service.GetAllProducts();
                    foreach (var p in list)
                    {
                        Console.WriteLine(p.name + "\t" + p.price + "\t" + p.warranty + "\t" + p.discount + "\t" + p.deliveryCharges);
                    }
                    Console.ReadKey();
                }
                else if (opt == 3)
                {
                    Console.Clear();
                    Console.Write("Enter product name: ");
                    string name = Console.ReadLine();
                    Console.Write("Enter new price: ");
                    decimal newPrice = decimal.Parse(Console.ReadLine());

                    if (service.UpdatePrice(name, newPrice))
                    {
                        Console.WriteLine("Price updated.");
                    }
                    else
                    {
                        Console.WriteLine("Product not found.");
                    }
                    Console.ReadKey();
                }
                else if (opt == 4)
                {
                    Console.Clear();
                    Console.Write("Enter product name to remove: ");
                    string name = Console.ReadLine();

                    if (service.RemoveItem(name))
                    {
                        Console.WriteLine("Product removed.");
                    }
                    else
                    {
                        Console.WriteLine("Product not found.");
                    }
                    Console.ReadKey();
                }
                else if (opt == 5)
                {
                    Console.Clear();
                    List<AdminModel> items = service.GetNextTwoRecords();
                    foreach (var p in items)
                    {
                        Console.WriteLine("Name: " + p.name + " | Price: " + p.price + " | Warranty: " + p.warranty + " | Discount: " + p.discount + " | Delivery: " + p.deliveryCharges);
                    }
                    Console.ReadKey();
                }
            }
        }
    }
}