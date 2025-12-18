using System;
using System.Collections.Generic;

namespace POS
{
    internal class ProductService
    {
        private ProductRepoDB dbRepo = new ProductRepoDB();

        public void AddProduct(ProductModel product)
        {
            dbRepo.Create(product);
        }

        public ProductModel FindProductByName(string name)
        {
            return dbRepo.FindByName(name);
        }

        public List<ProductModel> FindProductsByPrice(double price)
        {
            return dbRepo.FindByPrice(price);
        }

        public List<ProductModel> FindProductsByPriceRange(double minPrice, double maxPrice)
        {
            return dbRepo.FindByPriceRange(minPrice, maxPrice);
        }

        public List<ProductModel> FindProductByPriceDiff(double priceDiff)
        {
            return dbRepo.FindByPriceDiff(priceDiff);
        }

        public List<ProductModel> FindProductsBySubString(string subString)
        {
            return dbRepo.FindBySubString(subString);
        }

        public bool UpdateProduct(
            int productID,
            string newName,
            double newPurchasePrice,
            double newSalePrice,
            double newDiscount
        )
        {
            List<ProductModel> products = dbRepo.GetAll();

            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].GetProductID() == productID)
                {
                    products[i].SetName(newName);
                    products[i].SetPurchasePrice(newPurchasePrice);
                    products[i].SetSalePrice(newSalePrice);
                    products[i].SetDiscount(newDiscount);
                    return dbRepo.Update(productID, products[i]);
                }
            }
            return false;
        }

        public ProductModel FindProductByID(int id)
        {
            return dbRepo.FindByID(id);
        }

        public bool DeleteProduct(int productID)
        {
            return dbRepo.Delete(productID);
        }

        public List<ProductModel> GetAllProducts()
        {
            return dbRepo.GetAll();
        }
    }
}
