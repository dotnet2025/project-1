using MediatR;
using CleanArchitectureWebApi.Application.Features.Customers.Dtos;
using System;

namespace CleanArchitectureWebApi.Application.Features.Customers.Queries.GetCustomerById;

public class GetCustomerByIdQuery : IRequest<CustomerDto>
{
    public Guid Id { get; set; }
}
