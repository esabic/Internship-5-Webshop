using Webshop.Data;

namespace Webshop.Menus
{
    internal class MainMenu:BaseMenu
    {
        private readonly DataStore _dataStore;
        public MainMenu(DataStore dataStore)
        {
            _dataStore = dataStore;

            AddOption("Products", ()=> new ProductMenu(dataStore).Run("\nReturning to main menu........", "\nPRODUCT MENU"));
            AddOption("Orders", () => new OrderMenu(dataStore).Run("\nReturning to main menu........", "\nORDER MENU"));
            AddOption("Exit", () => { });
        }

        
        
    }
}
