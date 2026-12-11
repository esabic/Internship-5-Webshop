using Webshop.Models;
using Webshop.Data;
using Webshop.Enums;
using Webshop.Utils;

namespace Webshop.Features
{
    internal class ProductManager(DataStore dataStore)
    {
        private List<Product> _products = dataStore.Products;

        private const int MAX_PRODUCTS = 500;
        private const decimal MAX_PRICE = 10000M;
        public void PrintAllProducts() => PrintProducts(_products);

        public void AddProduct()
        {
            string productName = InputReader.ReadString("Write name of the product: ");
            Console.WriteLine();
            ProductCategory category = ChooseCategory();
            decimal price = InputReader.ReadDecimal($"Write the price of the product: ", 0M, MAX_PRICE);
            int stockQuantity = InputReader.ReadInt($"Write stock quantity of the product in range (1-{MAX_PRODUCTS}): ", 1, MAX_PRODUCTS);

            if(!InputReader.QuestionYesNo("Do you want to add new product"))
            {
                Console.WriteLine("Adding new product is canceled!\n");
                return;
            }

            Product newProduct = new Product(productName, category, price, stockQuantity);
            _products.Add(newProduct);
            Console.WriteLine("New product is successfully created!\n");
        }

        private ProductCategory ChooseCategory()
        {
            var category = Enum.GetValues<ProductCategory>();
            for (int i = 0; i < category.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {category[i]}");
            }

            var option = InputReader.ReadInt($"Choose between (1-{category.Length}): ", 1, category.Length);

            return category[option - 1];
        }

        public void FindProduct()
        {
            Console.WriteLine("\n1 - Search by name");
            Console.WriteLine("2 - Search by category");

            int option = InputReader.ReadInt("Choose an option (1-2): ", 1, 2);

            List<Product> results;

            if(option == 1)
            {
                string term = InputReader.ReadString("Write name of the product: ");

                results = Finder.ByName(_products, term);
            }

            else
            {
                ProductCategory category = ChooseCategory();

                results = Finder.ByCategory(_products, category);
            }

            PrintProducts(results);
        }

        private void PrintProducts(List<Product> products)
        {
            Console.WriteLine();

            if(products.Count == 0)
            {
                Console.WriteLine("No products found.");
                return;
            }

            foreach (var product in products)
            {
                Console.WriteLine($"[{product.Id}] {product.Name} | {product.Category} | {product.Price} EUR | in stock: {product.StockQuantity}");
            }
        }

        
    }
}
