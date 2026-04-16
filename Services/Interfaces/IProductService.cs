using Day1.Models;

namespace Day1.Services.Interfaces
{
    public interface IProductService : IService<ProductModel>
    {
        List<CategoryModel> GetCategories();
    }
}
