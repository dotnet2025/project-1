using MediatR;
using System;

namespace CleanArchitectureWebApi.Application.Features.Customers.Commands.CreateCustomer;

public class CreateCustomerCommand : IRequest<Guid>
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
}
