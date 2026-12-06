using System.Collections.Generic;

namespace AstroShopApplication.Customer
{
    internal class CustomerService
    {
        private CustomerRepository repo = new CustomerRepository();

        public List<CustomerModel> GetProducts()
        {
            return repo.FetchCustomerProductsFromDb();
        }

        public bool labtask(string name, decimal val)
        {
            var list = GetProducts();
            bool check = false;

            foreach (var item in list)
            {
                if (item.name == name && item.price == val)
                {
                    check = true;
                }
            }

            return check;
        }

        public bool BuyProduct(string buyName, int quantity, ref decimal total_bill)
        {
            var list = GetProducts();

            foreach (var p in list)
            {
                if (p.name == buyName)
                {
                    decimal item_price = p.price - (p.price * p.discount);
                    total_bill = total_bill + (item_price * quantity) + p.deliveryCharges;
                    return true;
                }
            }

            return false;
        }
    }
}