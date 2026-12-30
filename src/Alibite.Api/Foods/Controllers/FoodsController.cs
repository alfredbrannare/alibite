using Alibite.Api.Foods.DTOs;
using Alibite.Api.Foods.Services;
using Microsoft.AspNetCore.Mvc;

namespace Alibite.Api.Foods.Controllers;
[ApiController]
[Route("api/foods")]
public class FoodsController(FoodsService foodsService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateFoodRequest request)
    {
        var response = await foodsService.Create(request);
        return Created($"/api/foods/{response.Id}", response);
    }
}