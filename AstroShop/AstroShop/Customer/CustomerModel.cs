namespace AstroShop.Customer
{
    internal class CustomerModel
    {
        public string name;
        public decimal price;
        public int warranty;
        public decimal discount;
        public decimal deliveryCharges;

        public CustomerModel(string name, decimal price, int warranty, decimal discount, decimal deliveryCharges)
        {
            this.name = name;
            this.price = price;
            this.warranty = warranty;
            this.discount = discount;
            this.deliveryCharges = deliveryCharges;
        }
    }
}