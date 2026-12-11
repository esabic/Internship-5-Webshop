using Webshop.Data;
using Webshop.Features;

namespace Webshop.Menus
{
    internal class ProductMenu:BaseMenu
    {
        public ProductMenu(DataStore dataStore)
        {
            var product = new ProductManager(dataStore);

            AddOption("Show all products", () => product.PrintAllProducts());
            AddOption("Add new product", () => product.AddProduct());
            AddOption("Search product", () => product.FindProduct());
            AddOption("Return to previous menu", () => { });
        }
    }
}
