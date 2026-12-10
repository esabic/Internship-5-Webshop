using Webshop.Data;
using Webshop.Menus;
using Webshop.Features;

namespace Webshop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var store = new DataStore();
            new SeedData(store).Fill();

            new MainMenu(store).Run("\n\nClosing the application........\n\n", "MAIN MENU", pauseAfterAction:false);
        }
    }
}
