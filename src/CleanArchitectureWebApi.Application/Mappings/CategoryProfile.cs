using AutoMapper;
using CleanArchitectureWebApi.Application.Features.Categories.Commands.CreateCategory;
using CleanArchitectureWebApi.Application.Features.Categories.Commands.UpdateCategory;
using CleanArchitectureWebApi.Application.Features.Categories.Dtos;
using CleanArchitectureWebApi.Domain.Entities;

namespace CleanArchitectureWebApi.Application.Mappings;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        CreateMap<Category, CategoryDto>().ReverseMap();
        CreateMap<CreateCategoryCommand, Category>();
        CreateMap<UpdateCategoryCommand, Category>();
    }
}
