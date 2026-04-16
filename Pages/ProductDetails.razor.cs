using Day1.Models;
using Day1.Services.Interfaces;
using Microsoft.AspNetCore.Components;

namespace Day1.Pages
{
    public partial class ProductDetails
    {
        [Inject]
        public IProductService ProductService { get; set; } = default!;

        [Parameter]
        public int Id { get; set; }

        public ProductModel? SelectedProduct { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        protected override void OnParametersSet()
        {
            SelectedProduct = ProductService.GetProduct(Id);
            if (SelectedProduct is null)
            {
                return;
            }

            CategoryName = ProductService
                .GetCategories()
                .FirstOrDefault(c => c.Id == SelectedProduct.CategoryId)?.Name ?? "N/A";
        }
    }
}
