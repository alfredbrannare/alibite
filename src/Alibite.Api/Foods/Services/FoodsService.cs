using Alibite.Api.Foods.DTOs;
using Alibite.Api.Foods.Mapping;

namespace Alibite.Api.Foods.Services;

public class FoodsService
{
    public FoodResponse Create(CreateFoodRequest request)
    {
        var food = request.ToEntity();
        //Database stuff to get ID
        return food.ToResponse();
    }
}