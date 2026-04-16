using Day1.Models;
using Day1.Services.Interfaces;

namespace Day1.Services
{
    public class ProductService : IProductService
    {
        private readonly List<ProductModel> _products = new()
        {
            new ProductModel { Id = 1, Name = "Smartphone", Price = 699.99, ImageUrl = "https://picsum.photos/200", CategoryId = 1 },
            new ProductModel { Id = 2, Name = "Laptop", Price = 999.99, ImageUrl = "https://picsum.photos/200", CategoryId = 1 },
            new ProductModel { Id = 3, Name = "Headphones", Price = 199.99, ImageUrl = "https://picsum.photos/200", CategoryId = 1 },
            new ProductModel { Id = 4, Name = "Novel", Price = 14.99, ImageUrl = "https://picsum.photos/200", CategoryId = 2 },
            new ProductModel { Id = 5, Name = "Biography", Price = 24.99, ImageUrl = "https://picsum.photos/200", CategoryId = 2 },
            new ProductModel { Id = 6, Name = "T-Shirt", Price = 19.99, ImageUrl = "https://picsum.photos/200", CategoryId = 3 },
            new ProductModel { Id = 7, Name = "Jeans", Price = 49.99, ImageUrl = "https://picsum.photos/200", CategoryId = 3 },
            new ProductModel { Id = 8, Name = "Jacket", Price = 89.99, ImageUrl = "https://picsum.photos/200", CategoryId = 3 },
            new ProductModel { Id = 9, Name = "Tablet", Price = 499.99, ImageUrl = "https://picsum.photos/200", CategoryId = 1 }
        };

        private readonly List<CategoryModel> _categories = new()
        {
            new CategoryModel { Id = 1, Name = "Electronics", Description = "Devices and gadgets" },
            new CategoryModel { Id = 2, Name = "Books", Description = "Fiction and non-fiction books" },
            new CategoryModel { Id = 3, Name = "Clothing", Description = "Men's and women's apparel" }
        };

        public List<ProductModel> GetAll()
        {
            return _products;
        }

        public ProductModel? GetProduct(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public bool Edit(ProductModel model)
        {
            var existingProduct = _products.FirstOrDefault(p => p.Id == model.Id);
            if (existingProduct is null)
            {
                return false;
            }

            existingProduct.Name = model.Name;
            existingProduct.Price = model.Price;
            existingProduct.ImageUrl = model.ImageUrl;
            existingProduct.CategoryId = model.CategoryId;

            return true;
        }

        public List<CategoryModel> GetCategories()
        {
            return _categories;
        }
    }
}
