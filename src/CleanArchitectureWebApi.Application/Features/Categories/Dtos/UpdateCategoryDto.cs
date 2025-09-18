namespace CleanArchitectureWebApi.Application.Features.Categories.Dtos;

public class UpdateCategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}
