using SalesStockAnalyzer.Models;
using SalesStockAnalyzer.Services.Interface;
using System.ComponentModel.Composition;

namespace SalesStockAnalyzer.Services
{
    [Export(typeof(IProductsNotSoldService))]
    internal class ProductsNotSoldService : IProductsNotSoldService
    {
        public void ShowProductsNotSold(ProductsModel products)
        {
            List<ProductModel> productsNotSold = GetProductsNotSold(products);

            foreach (ProductModel product in productsNotSold)
            {
                Console.WriteLine(product.ToString("Product Not Sold"));
            }
        }

        private List<ProductModel> GetProductsNotSold(ProductsModel products)
        {
            List<ProductModel> productsNotSold = new();

            foreach (ProductModel product in products.Products)
            {
                if (product.SalesInfo!.SoldQuantity == 0)
                {
                    productsNotSold.Add(product);
                }
            }

            return productsNotSold;
        }
    }
}