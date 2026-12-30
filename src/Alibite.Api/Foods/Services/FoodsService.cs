using Alibite.Api.Data;
using Alibite.Api.Foods.DTOs;
using Alibite.Api.Foods.Mapping;

namespace Alibite.Api.Foods.Services;

public class FoodsService(AlibiteDbContext dbContext)
{
    public async Task<FoodResponse> Create(CreateFoodRequest request)
    {
        var food = request.ToEntity();
        dbContext.Foods.Add(food);
        await dbContext.SaveChangesAsync();
        return food.ToResponse();
    }
}