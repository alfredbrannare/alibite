namespace Alibite.Api.Foods.Entities;

public class Food
{
    public int Id { get; init; }
    public required string Name { get; set; }
    public int? TotalGrams { get; set; }
    public bool IngredientsComplete { get; set; }
    public bool Archived { get; set; }
    public int? CountsAsFoodId { get; set; }
}