using Webshop.Models;
using Webshop.Enums;
namespace Webshop.Utils
{
    internal static class Finder
    {
       public static List<Product>ByName(IEnumerable<Product> products, string term)=>
            products.Where(p=>p.Name.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();

       public static List<Product> ByCategory(IEnumerable<Product> products, ProductCategory category)=>
            products.Where(p=>p.Category==category).ToList(); 
    }
}
