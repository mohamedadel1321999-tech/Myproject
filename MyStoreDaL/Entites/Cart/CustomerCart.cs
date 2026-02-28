namespace MyStoreDaL.Entites.Cart
{
    public class CustomerCart
    {
        // الفرونت إند في SkiNet بيدور على كلمة id (سمول) 
        // عشان كدة لازم نسميها Id هنا والـ Serializer هيحولها لـ id
        public string id { get; set; } = Guid.NewGuid().ToString();

        public List<CartItem> Items { get; set; } = new();

        // الخصائص دي إجبارية عشان الـ Checkout يشتغل وما يرجعش undefined
        public int? DeliveryMethodId { get; set; }
        public string? ClientSecret { get; set; }
        public string? PaymentIntentId { get; set; }
        public decimal ShippingPrice { get; set; }

        public CustomerCart() { } // Constructor فاضي عشان الـ Deserialization

        public CustomerCart(string id)
        {
            this.id = id;
        }
    }
}