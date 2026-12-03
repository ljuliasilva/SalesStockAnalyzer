using SalesStockAnalyzer.Controller;
using SalesStockAnalyzer.Enums;
using SalesStockAnalyzer.Handlers;
using SalesStockAnalyzer.Models;
using SalesStockAnalyzer.Presentation;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;

namespace SalesStockAnalyzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StartApplication();
        }

        #region Private Methods

        private static void StartApplication()
        {
            var products = LoadProducts();

            // Initializes the Managed Extensibility Framework (MEF).
            var catalog = new AssemblyCatalog(typeof(ReportController).Assembly);

            using var container = new CompositionContainer(catalog);

            var reportController = InitializeReportController(container);

            // Keeps the application running until Exit is selected.
            RunMenu(reportController, products);
        }

        private static ProductsModel LoadProducts()
        {
            // Loads and deserializes the XML file.

            var configurationHandler = new ConfigurationHandler();

            var xmlReader = new XmlHandler();
            var xmlManipulator = new XmlHandler();

            var filePath = configurationHandler.GetXmlFilePath();

            var xml = xmlReader.ReadXml(filePath);

            return xmlManipulator.GetProducts(xml);
        }

        private static ReportController InitializeReportController(
            CompositionContainer container)
        {
            var reportController = new ReportController();

            // Injects dependencies marked with [Import] using MEF.
            container.ComposeParts(reportController);

            return reportController;
        }

        private static void RunMenu(
            ReportController reportController,
            ProductsModel products)
        {
            while (true)
            {
                Console.Clear();

                var option = Menu.Show();

                if (!Enum.IsDefined(typeof(MenuOptionsEnum), option))
                {
                    Console.Clear();

                    Console.WriteLine("Invalid option. Please try again.\n");
                    Console.WriteLine("Press any key to return to the menu...");

                    Console.ReadKey();

                    continue;
                }

                if (option == (int)MenuOptionsEnum.Exit)
                {
                    Console.Clear();

                    Console.WriteLine("Exiting application...");

                    break;
                }

                // Clears the console before displaying the selected report.
                Console.Clear();

                reportController.ShowReport(products, option);

                Console.WriteLine("\nPress any key to return to the menu...");

                Console.ReadKey();
            }
        }

        #endregion
    }
}