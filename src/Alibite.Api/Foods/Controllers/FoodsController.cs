using Alibite.Api.Foods.DTOs;
using Alibite.Api.Foods.Services;
using Microsoft.AspNetCore.Mvc;

namespace Alibite.Api.Foods.Controllers;
[ApiController]
[Route("api/foods")]
public class FoodsController(FoodsService foodsService) : ControllerBase
{
    [HttpPost]
    public IActionResult Create(CreateFoodRequest request)
    {
        var response = foodsService.Create(request);
        return Created($"/api/foods/{response.Id}", response);
    }
}