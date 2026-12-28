using Alibite.Api.Foods.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Alibite.Api.Foods.Controllers;
[ApiController]
[Route("api/foods")]
public class FoodsController : ControllerBase
{
    [HttpPost]
    public IActionResult Create(CreateFoodRequest request)
    {
        return Ok(request);
    }
}