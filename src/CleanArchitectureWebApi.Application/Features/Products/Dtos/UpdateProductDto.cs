namespace CleanArchitectureWebApi.Application.Features.Products.Dtos;

public class UpdateProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public Guid CategoryId { get; set; }
    public bool IsActive { get; set; }
}
