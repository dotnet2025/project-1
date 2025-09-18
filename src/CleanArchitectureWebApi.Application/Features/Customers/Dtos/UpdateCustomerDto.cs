namespace CleanArchitectureWebApi.Application.Features.Customers.Dtos;

public class UpdateCustomerDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
}
