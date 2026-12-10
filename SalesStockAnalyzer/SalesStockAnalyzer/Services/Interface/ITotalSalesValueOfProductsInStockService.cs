using SalesStockAnalyzer.Models;

namespace SalesStockAnalyzer.Services.Interface
{
    public interface ITotalSalesValueOfProductsInStockService
    {
        void ShowTotalSalesValueOfProductsInStock(ProductsModel products);
    }
}