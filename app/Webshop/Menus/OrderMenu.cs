using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Webshop.Data;

namespace Webshop.Menus
{
    internal class OrderMenu:BaseMenu
    {
        private readonly DataStore _dataStore;
        public OrderMenu(DataStore datastore)
        {
            _dataStore = datastore;

            AddOption("Show all orders", ()=>{ });
            AddOption("New order", () => { });
            AddOption("Change order status", () => { });
            AddOption("Returning to previous menu", () => { });
        }

    }
}
