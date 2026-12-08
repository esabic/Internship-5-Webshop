using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Webshop.Data;

namespace Webshop.Menus
{
    internal class ProductMenu:BaseMenu
    {
        private readonly DataStore _dataStore;

        public ProductMenu(DataStore dataStore)
        {
            _dataStore = dataStore;

            AddOption("Show all products", () => { });
            AddOption("Add new product", () => { });
            AddOption("Search product", () => { });
            AddOption("Returning to previous menu", () => { });
        }
    }
}
