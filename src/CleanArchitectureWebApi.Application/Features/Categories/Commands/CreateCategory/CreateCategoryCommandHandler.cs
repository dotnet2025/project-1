using AutoMapper;
using MediatR;
using CleanArchitectureWebApi.Application.Interfaces;
using CleanArchitectureWebApi.Domain.Entities;

namespace CleanArchitectureWebApi.Application.Features.Categories.Commands.CreateCategory;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Guid>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public CreateCategoryCommandHandler(ICategoryRepository categoryRepository, IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = _mapper.Map<Category>(request);
        return await _categoryRepository.AddAsync(category);
    }
}
