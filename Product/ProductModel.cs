using System;

namespace POS
{
    internal class ProductModel
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public double PurchasePrice { get; set; }
        public double SalePrice { get; set; }
        public double Discount { get; set; }

        public ProductModel(string name, double purchasePrice, double salePrice, double discount)
        {
            Name = name;
            PurchasePrice = purchasePrice;
            SalePrice = salePrice;
            Discount = discount;
        }

        public ProductModel(
            int productID,
            string name,
            double purchasePrice,
            double salePrice,
            double discount
        )
        {
            ProductID = productID;
            Name = name;
            PurchasePrice = purchasePrice;
            SalePrice = salePrice;
            Discount = discount;
        }

        public int GetProductID() => ProductID;

        public string GetName() => Name;

        public double GetPurchasePrice() => PurchasePrice;

        public double GetSalePrice() => SalePrice;

        public double GetDiscount() => Discount;

        public void SetName(string name) => Name = name;

        public void SetPurchasePrice(double purchasePrice) => PurchasePrice = purchasePrice;

        public void SetSalePrice(double salePrice) => SalePrice = salePrice;

        public void SetDiscount(double discount) => Discount = discount;

        public string ToDataString()
        {
            return $"{ProductID},{Name},{PurchasePrice},{SalePrice},{Discount}";
        }

        public override string ToString()
        {
            return $"ProductID: {ProductID}, Name: {Name}, Purchase: {PurchasePrice}, Sale: {SalePrice}, Discount: {Discount}%";
        }
    }
}
