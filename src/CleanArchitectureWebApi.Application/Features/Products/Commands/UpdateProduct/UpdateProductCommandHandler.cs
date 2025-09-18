using AutoMapper;
using MediatR;
using CleanArchitectureWebApi.Application.Interfaces;
using CleanArchitectureWebApi.Domain.Entities;

namespace CleanArchitectureWebApi.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public UpdateProductCommandHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = _mapper.Map<Product>(request);
        return await _productRepository.UpdateAsync(product);
    }
}
