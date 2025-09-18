using MediatR;
using CleanArchitectureWebApi.Application.Features.Categories.Dtos;
using System;

namespace CleanArchitectureWebApi.Application.Features.Categories.Queries.GetCategoryById;

public class GetCategoryByIdQuery : IRequest<CategoryDto>
{
    public Guid Id { get; set; }
}
