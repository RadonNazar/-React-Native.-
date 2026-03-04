using Categories.DAL.Models;

namespace Categories.DAL.Repositories;

public class CategoryRepository
{
    public List<Category> GetCategories()
    {
        return new List<Category>
        {
            new Category { Id = 1, Name = "Women", ImageUrl = "http://localhost:5007/images/women.jpg"},
            new Category { Id = 2, Name = "Men", ImageUrl = "http://localhost:5007/images/men.jpg"},
            new Category { Id = 3, Name = "Shoes", ImageUrl = "http://localhost:5007/images/shoes.jpg"},
            new Category { Id = 4, Name = "Accessories", ImageUrl = "http://localhost:5007/images/accessories.jpg"}
        };
    }
}