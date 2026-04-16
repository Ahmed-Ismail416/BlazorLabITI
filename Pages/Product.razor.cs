using Day1.Models;
using Day1.Services.Interfaces;
using Microsoft.AspNetCore.Components;

namespace Day1.Pages
{
    public partial class Product
    {
        [Inject]
        public IProductService ProductService { get; set; } = default!;

        public List<ProductModel> Products { get; set; } = new();
        public List<CategoryModel> Categories { get; set; } = new();

        protected override void OnInitialized()
        {
            Products = ProductService.GetAll();
            Categories = ProductService.GetCategories();
        }

        public string GetCategoryName(int categoryId)
        {
            return Categories.FirstOrDefault(c => c.Id == categoryId)?.Name ?? "N/A";
        }
    }
}
