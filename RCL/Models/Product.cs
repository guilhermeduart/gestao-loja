using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RCL.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public string Category { get; set; }
        public int StockQuantity { get; set; }

        // Construtor padrão
        public Product() { }

        // Construtor com parâmetros
        public Product(int id, string name, string description, decimal price, string imageUrl, string category, int stockQuantity)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            ImageUrl = imageUrl;
            Category = category;
            StockQuantity = stockQuantity;
        }

        // Método para verificar se o produto está em estoque
        public bool IsInStock()
        {
            return StockQuantity > 0;
        }

        // Método para aplicar desconto no preço
        public void ApplyDiscount(decimal percentage)
        {
            if (percentage > 0 && percentage <= 100)
            {
                Price -= Price * (percentage / 100);
            }
        }

        // Método para atualizar a quantidade em estoque
        public void UpdateStock(int quantity)
        {
            StockQuantity = quantity;
        }
    }
}
