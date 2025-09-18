using MediatR;
using CleanArchitectureWebApi.Application.Features.Products.Dtos;
using System;

namespace CleanArchitectureWebApi.Application.Features.Products.Queries.GetProductById;

public class GetProductByIdQuery : IRequest<ProductDto>
{
    public Guid Id { get; set; }
}
