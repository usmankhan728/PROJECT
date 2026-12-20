namespace AstroShop.Admin
{
    internal class AdminModel
    {
        public string name;
        public decimal price;
        public int warranty;
        public decimal discount;
        public decimal deliveryCharges;

        public AdminModel(string name, decimal price, int warranty, decimal discount, decimal deliveryCharges)
        {
            this.name = name;
            this.price = price;
            this.warranty = warranty;
            this.discount = discount;
            this.deliveryCharges = deliveryCharges;
        }
    }
}