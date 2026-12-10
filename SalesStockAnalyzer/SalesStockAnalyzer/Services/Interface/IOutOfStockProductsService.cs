using SalesStockAnalyzer.Models;

namespace SalesStockAnalyzer.Services.Interface
{
    public interface IOutOfStockProductsService
    {
        void ShowOutOfStockProducts(ProductsModel products);
    }
}