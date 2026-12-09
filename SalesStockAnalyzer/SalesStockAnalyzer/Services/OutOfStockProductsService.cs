using SalesStockAnalyzer.Models;
using SalesStockAnalyzer.Services.Interface;
using System.ComponentModel.Composition;

namespace SalesStockAnalyzer.Services
{
    [Export(typeof(IOutOfStockProductsService))]
    public class OutOfStockProductsService : IOutOfStockProductsService
    {
        public void ShowOutOfStockProducts(ProductsModel products)
        {
            List<ProductModel> outOfStockProducts = GetOutOfStockProducts(products);

            foreach (ProductModel product in outOfStockProducts)
            {
                Console.WriteLine(product.ToString("Out Of Stock Product"));
            }
        }

        private List<ProductModel> GetOutOfStockProducts(ProductsModel products)
        {
            List<ProductModel> outOfStockProducts = new();

            foreach (ProductModel product in products.Products)
            {
                if (product.SalesInfo!.InStockQuantity == 0)
                {
                    outOfStockProducts.Add(product);
                }
            }

            return outOfStockProducts;
        }
    }
}