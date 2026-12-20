using AstroShop.Admin;
using AstroShop.Customer;
using System;

namespace AstroShop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AdminUI adminUI = new AdminUI();
            CustomerUI customerUI = new CustomerUI();

            int choice = 0;
            while (choice != 3)
            {
                Console.Clear();
                Console.WriteLine("|**************************************|");
                Console.WriteLine("|======================================|");
                Console.WriteLine("       ------------------------      ");
                Console.WriteLine("       |       ASTRO SHOP      |     ");
                Console.WriteLine("              |MANAGEMENT|          ");
                Console.WriteLine("              ------------      ");
                Console.WriteLine("|======================================|");
                Console.WriteLine("|**************************************|\n");
                Console.WriteLine("(1)...Admin");
                Console.WriteLine("(2)...Customer");
                Console.WriteLine("(3)...Exit");
                Console.WriteLine("\n========================================");
                Console.Write("Select option: ");
                choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    adminUI.OpenAdminMenu();
                }
                else if (choice == 2)
                {
                    customerUI.OpenCustomerMenu();
                }
            }
        }
    }
}