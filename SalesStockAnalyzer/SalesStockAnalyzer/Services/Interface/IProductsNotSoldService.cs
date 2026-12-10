using SalesStockAnalyzer.Models;

namespace SalesStockAnalyzer.Services.Interface
{
    public interface IProductsNotSoldService
    {
        void ShowProductsNotSold(ProductsModel products);
    }
}