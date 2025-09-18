using MediatR;
using CleanArchitectureWebApi.Application.Features.Categories.Dtos;

namespace CleanArchitectureWebApi.Application.Features.Categories.Queries.GetAllCategories;

public class GetAllCategoriesQuery : IRequest<IEnumerable<CategoryDto>>
{
}
