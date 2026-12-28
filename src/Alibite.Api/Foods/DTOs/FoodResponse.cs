namespace Alibite.Api.Foods.DTOs;

public record FoodResponse(
    int Id,
    string Name,
    bool IngredientsComplete,
    int? TotalGrams,
    int? CountsAsFoodId
    );