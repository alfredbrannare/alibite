using Alibite.Api.Foods.DTOs;
using Alibite.Api.Foods.Entities;

namespace Alibite.Api.Foods.Mapping;

public static class FoodMappings
{
    public static FoodResponse ToResponse(this Food food)
    {
        return new FoodResponse(food.Id, food.Name, food.IngredientsComplete, food.TotalGrams, food.CountsAsFoodId);
    }

    public static Food ToEntity(this CreateFoodRequest request)
    {
        return new Food{Name = request.Name, IngredientsComplete = request.IngredientsComplete, TotalGrams = request.TotalGrams, CountsAsFoodId = request.CountsAsFoodId};
    }
}