namespace Alibite.Api.Foods.DTOs;

public record CreateFoodRequest(
    string Name,
    bool IngredientsComplete,
    int? TotalGrams,
    int? CountsAsFoodId
    );