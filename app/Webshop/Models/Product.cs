using Webshop.Enums;

namespace Webshop.Models
{
    internal class Product
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Name { get; set; }
        public ProductCategory Category { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; private set; }

        public Product(string name, ProductCategory category,decimal price, int stockQuantity)
        {
            Name = name;
            Category = category;
            Price = price;
            StockQuantity = stockQuantity;
        }
        public bool HasEnoughStock(int quantity)
        {
            return StockQuantity >= quantity;
        }

        public bool DecrementStockQuantity(int quantity)
        {
            if(!HasEnoughStock(quantity))
            {
                return false;
            }

            StockQuantity -= quantity;
            return true;
        }

        public void IncrementStockQuantity(int quantity)
        {
            StockQuantity += quantity;
        }

    }
}
