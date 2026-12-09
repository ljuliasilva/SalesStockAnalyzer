using SalesStockAnalyzer.Models;

namespace SalesStockAnalyzer.Services.Interface
{
    public interface IQuantityOfProductsInStockService
    {
        void ShowQuantityOfProductsInStock(ProductsModel products);
    }
}