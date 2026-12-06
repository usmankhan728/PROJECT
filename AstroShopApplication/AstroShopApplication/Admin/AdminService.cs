using System;
using System.Collections.Generic;

namespace AstroShopApplication.Admin
{
    internal class AdminService
    {
        private AdminRepository repo = new AdminRepository();
        private int currentIndex = 0;

        public List<AdminModel> GetAllProducts()
        {
            List<AdminModel> list = repo.FetchProductsFromDb();

            return list;
        }

        public void AddItem(string name, decimal price, int warranty, decimal discount, decimal delivery)
        {
            List<AdminModel> list = GetAllProducts();
            AdminModel a = new AdminModel(name, price, warranty, discount, delivery);

            list.Add(a);

            repo.InsertProductToDb(a);

           // repo.SaveProducts(list)
        }

        public bool RemoveItem(string targetName)
        {
            List<AdminModel> list = GetAllProducts();
            bool found = false;

            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i].name.Trim().ToLower() == targetName.Trim().ToLower())
                {
                    list.RemoveAt(i);
                    found = true;
                }
            }

            if (found)
            {
                //repo.SaveProducts(list);

                repo.SaveProductsToDb(list);
                currentIndex = 0;
                return true;
            }

            return false;
        }

        public bool UpdatePrice(string targetName, decimal newPrice)
        {
            List<AdminModel> list = GetAllProducts();
            bool updated = false;

            foreach (var p in list)
            {
                if (string.Equals(p.name, targetName, StringComparison.OrdinalIgnoreCase))
                {
                    p.price = newPrice;
                    updated = true;
                }
            }

            if (updated)
            {
                repo.SaveProductsToDb(list);
                //repo.SaveProducts(list);
            }

            return updated;
        }

        public List<AdminModel> GetNextTwoRecords()
        {
            List<AdminModel> all = GetAllProducts();
            List<AdminModel> page = new List<AdminModel>();

            if (all.Count == 0)
            {
                return page;
            }

            if (currentIndex >= all.Count)
            {
                currentIndex = 0;
            }

            for (int i = currentIndex; i < all.Count && page.Count < 2; i++)
            {
                page.Add(all[i]);
            }

            currentIndex += page.Count;
            if (currentIndex >= all.Count)
            {
                currentIndex = 0;
            }

            return page;
        }
    }
}