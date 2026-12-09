using Webshop.Models;
using Webshop.Data;

namespace Webshop.Features
{
    internal class ProductManager(DataStore dataStore)
    {
        private List<Product> _products = dataStore.Products;
        public void PrintAllProducts()
        {
            Console.WriteLine();

            foreach (var product in _products)
            {
                Console.WriteLine($"[{product.Id}] {product.Name} | {product.Category} | {product.Price} | in stock: {product.StockQuantity}");
            }
        }
    }
}
