using System;

namespace POS
{
    public class OrderItemModel
    {
        public string ProductName { get; set; }
        public double PriceAtSale { get; set; }
        public double DiscountAtSale { get; set; }
        public int Quantity { get; set; }

        public OrderItemModel(string name, double price, double discount, int quantity)
        {
            ProductName = name;
            PriceAtSale = price;
            DiscountAtSale = discount;
            Quantity = quantity;
        }

        public string GetProductName() => ProductName;

        public double GetPriceAtSale() => PriceAtSale;

        public double GetDiscountAtSale() => DiscountAtSale;

        public int GetQuantity() => Quantity;

        public void SetProductName(string name) => ProductName = name;

        public void SetPriceAtSale(double price) => PriceAtSale = price;

        public void SetDiscountAtSale(double discount) => DiscountAtSale = discount;

        public void SetQuantity(int quantity) => Quantity = quantity;

        public double GetSubtotal()
        {
            double discountedPrice = PriceAtSale - (PriceAtSale * DiscountAtSale / 100);
            return discountedPrice * Quantity;
        }

        public override string ToString()
        {
            return $"Name: {ProductName}, Price: {PriceAtSale}, Discount: {DiscountAtSale}, Quantity: {Quantity}";
        }
    }
}
