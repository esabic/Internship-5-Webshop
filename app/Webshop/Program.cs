using Webshop.Models;

namespace Webshop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var p = new Product("Tipkovnica K1", ProductCategory.Peripherals, 49.99m, 12);

            Console.WriteLine(p.Name);
            Console.WriteLine(p.DecrementStockQuantity(5));   // True
            Console.WriteLine(p.StockQuantity);               // 7
            Console.WriteLine(p.DecrementStockQuantity(10));  // False
            Console.WriteLine(p.StockQuantity);
        }
    }
}
