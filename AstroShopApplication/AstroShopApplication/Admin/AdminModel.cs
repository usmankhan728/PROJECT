namespace AstroShopApplication.Admin
{
    public class AdminModel
    {
        public string name { get; set; } = string.Empty;
        public decimal price{ get; set; }
        public int warranty{ get; set; }
        public decimal discount{ get; set; }
        public decimal deliveryCharges{ get; set; }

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