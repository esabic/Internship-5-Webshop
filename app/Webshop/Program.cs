using Webshop.Data;

namespace Webshop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var store = new DataStore();
            new SeedData(store).Fill();

        }
    }
}
