using MediatR;
using System;

namespace CleanArchitectureWebApi.Application.Features.Products.Commands.DeleteProduct;

public class DeleteProductCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}
