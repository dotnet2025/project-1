using MediatR;
using CleanArchitectureWebApi.Application.Features.Products.Dtos;

namespace CleanArchitectureWebApi.Application.Features.Products.Queries.GetAllProducts;

public class GetAllProductsQuery : IRequest<IEnumerable<ProductDto>>
{
}
