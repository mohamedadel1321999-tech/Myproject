namespace MyStoreDaL.Entites.Cart
{
    public class CustomerCart
    {
        public string id { get; set; } = Guid.NewGuid().ToString();

        public List<CartItem> Items { get; set; } = new();
        public int? DeliveryMethodId { get; set; }
        public string? ClientSecret { get; set; }
        public string? PaymentIntentId { get; set; }
        public decimal ShippingPrice { get; set; }

        public Coupon? Coupon { get; set; }

        public CustomerCart() { } 

        public CustomerCart(string id)
        {
            this.id = id;
        }
    }
}