using SalesStockAnalyzer.Enums;
using SalesStockAnalyzer.Models;
using SalesStockAnalyzer.Services.Interface;
using System.ComponentModel.Composition;

namespace SalesStockAnalyzer.Controller
{
    public class ReportController
    {
        [Import]
        public IQuantityOfProductsInStockService? QuantityOfProductsInStockService { get; set; }
       
        [Import]
        public IBestSellingProductService? BestSellingProduct { get; set; }

        [Import]
        public ITotalSalesValueOfProductsInStockService? TotalSalesValueOfProductsInStock { get; set; }

        [Import]
        public IOutOfStockProductsService? OutOfStockProductsService { get; set; }

        [Import]
        public IProductsNotSoldService? ProductsNotSoldService { get; set; }

        public void ShowReport(ProductsModel products, int option)
        {
            switch ((MenuOptionsEnum)option)
            {
                case MenuOptionsEnum.BestSellingProduct:
                    BestSellingProduct?.ShowBestSellingProduct(products);
                    break;

                case MenuOptionsEnum.QuantityOfProductsInStock:
                    QuantityOfProductsInStockService?.ShowQuantityOfProductsInStock(products);
                    break;

                case MenuOptionsEnum.TotalSalesValueOfProductsInStock:
                    TotalSalesValueOfProductsInStock?.ShowTotalSalesValueOfProductsInStock(products);
                    break;

                case MenuOptionsEnum.MostProfitableProduct:

                case MenuOptionsEnum.ProductsThatHaveNotBeenSold:
                    ProductsNotSoldService?.ShowProductsNotSold(products);
                    break;

                case MenuOptionsEnum.OutOfStockProducts:
                    OutOfStockProductsService?.ShowOutOfStockProducts(products);
                    break;

                case MenuOptionsEnum.ExecuteAllOptions:
                    Console.WriteLine("This option is not implemented yet.");
                    break;

                default:
                    throw new InvalidOperationException("Invalid menu option.");
            }
        }
    }
}