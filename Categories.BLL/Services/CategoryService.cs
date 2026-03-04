using CategoriesApi.Models;

namespace Categories.BLL.Services;

public class CategoryService
{
    public List<CategoryDto> GetCategories(string baseUrl)
    {
        return new List<CategoryDto>
        {
            new() { Id = 1, Name = "Women", ImageUrl = $"{baseUrl}/images/women.jpg" },
            new() { Id = 2, Name = "Men", ImageUrl = $"{baseUrl}/images/men.jpg" },
            new() { Id = 3, Name = "Shoes", ImageUrl = $"{baseUrl}/images/shoes.jpg" },
            new() { Id = 4, Name = "Accessories", ImageUrl = $"{baseUrl}/images/accessories.jpg" },
        };
    }
}