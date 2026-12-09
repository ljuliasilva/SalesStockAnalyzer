using SalesStockAnalyzer.Models;
using SalesStockAnalyzer.Services.Interface;
using System.ComponentModel.Composition;

namespace SalesStockAnalyzer.Services
{
    [Export(typeof(IQuantityOfProductsInStockService))]
    public class QuantityOfProductsInStockService : IQuantityOfProductsInStockService
    {
        public void ShowQuantityOfProductsInStock(ProductsModel products)
        {
            int totalQuantity = GetTotalQuantityOfProductsInStock(products);
            Console.WriteLine("=== Quantity Of Products In Stock ===");
            Console.WriteLine($"Total Quantity: {totalQuantity}");
        }
        private int GetTotalQuantityOfProductsInStock(ProductsModel products)
        {
            int totalQuantity = 0;
            foreach (ProductModel product in products.Products)
            {
                totalQuantity += product.SalesInfo!.InStockQuantity;
            }
            return totalQuantity;
        }
    }
}