using Day1.Models;
using Day1.Services.Interfaces;
using Microsoft.AspNetCore.Components;

namespace Day1.Pages
{
    public partial class ProductEdit
    {
        [Inject]
        public IProductService ProductService { get; set; } = default!;
      
        [Inject]
        //to route to product details page after edit
        public NavigationManager NavigationManager { get; set; } = default!;

        [Parameter]
        public int Id { get; set; }

        public ProductModel? EditableProduct { get; set; }
        public List<CategoryModel> Categories { get; set; } = new();
        public string StatusMessage { get; set; } = string.Empty;

        protected override void OnParametersSet()
        {
            Categories = ProductService.GetCategories();


            var product = ProductService.GetProduct(Id);
            if (product is null)
            {
                EditableProduct = null;
                return;
            }

            EditableProduct = new ProductModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId
            };
        }

        public void HandleEdit()
        {
            if (EditableProduct is null)
            {
                return;
            }

            var isUpdated = ProductService.Edit(EditableProduct);
            NavigationManager.NavigateTo("/products/allproduct");
        }
    }
}
