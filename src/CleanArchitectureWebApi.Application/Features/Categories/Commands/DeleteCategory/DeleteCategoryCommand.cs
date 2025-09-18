using MediatR;
using System;

namespace CleanArchitectureWebApi.Application.Features.Categories.Commands.DeleteCategory;

public class DeleteCategoryCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}
