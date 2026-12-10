using SalesStockAnalyzer.Models;
using SalesStockAnalyzer.Services.Interface;
using System.ComponentModel.Composition;

namespace SalesStockAnalyzer.Services
{
    [Export(typeof(ITotalSalesValueOfProductsInStockService))]
    public class TotalSalesValueOfProductsInStockService : ITotalSalesValueOfProductsInStockService
    {
        public void ShowTotalSalesValueOfProductsInStock(ProductsModel products)
        {
            decimal totalSalesValue = GetTotalSalesValueOfProductsInStock(products);

            Console.WriteLine("=== Total Sales Value Of Products In Stock ===");
            Console.WriteLine($"Total Value: {totalSalesValue:C}");
        }

        private decimal GetTotalSalesValueOfProductsInStock(ProductsModel products)
        {
            decimal totalValue = 0;

            foreach (ProductModel product in products.Products)
            {
                totalValue += (decimal)product.Details!.Price * product.SalesInfo!.InStockQuantity;
            }

            return totalValue;
        }
    }
}