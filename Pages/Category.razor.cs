using Day1.Models;

namespace Day1.Pages
{
    public partial class Category
    {
        public static List<CategoryModel> Categories = new List<CategoryModel>
            {
                new CategoryModel { Id = 1, Name = "Electronics", Description = "Devices and gadgets" },
                new CategoryModel { Id = 2, Name = "Books", Description = "Fiction and non-fiction books" },
                new CategoryModel { Id = 3, Name = "Clothing", Description = "Men's and women's apparel"}
            };
    }
}
