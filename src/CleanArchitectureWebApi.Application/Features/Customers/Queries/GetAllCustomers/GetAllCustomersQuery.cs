using MediatR;
using CleanArchitectureWebApi.Application.Features.Customers.Dtos;

namespace CleanArchitectureWebApi.Application.Features.Customers.Queries.GetAllCustomers;

public class GetAllCustomersQuery : IRequest<IEnumerable<CustomerDto>>
{
}
