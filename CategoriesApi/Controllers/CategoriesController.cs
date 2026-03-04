using Microsoft.AspNetCore.Mvc;
using Categories.BLL.Services;
using CategoriesApi.Models;

namespace CategoriesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly CategoryService _service;

    public CategoriesController()
    {
        _service = new CategoryService();
    }

    [HttpGet]
    public ActionResult<List<CategoryDto>> Get()
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";

        var categories = _service.GetCategories(baseUrl);

        return Ok(categories);
    }
}