using AutoMapper;
using CleanArchitectureWebApi.Application.Features.Products.Commands.CreateProduct;
using CleanArchitectureWebApi.Application.Features.Products.Commands.UpdateProduct;
using CleanArchitectureWebApi.Application.Features.Products.Dtos;
using CleanArchitectureWebApi.Domain.Entities;

namespace CleanArchitectureWebApi.Application.Mappings;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductDto>().ReverseMap();
        CreateMap<CreateProductCommand, Product>();
        CreateMap<UpdateProductCommand, Product>();
    }
}
