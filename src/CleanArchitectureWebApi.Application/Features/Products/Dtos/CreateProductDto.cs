namespace CleanArchitectureWebApi.Application.Features.Products.Dtos;

public class CreateProductDto
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public Guid CategoryId { get; set; }
    public bool IsActive { get; set; }
}
