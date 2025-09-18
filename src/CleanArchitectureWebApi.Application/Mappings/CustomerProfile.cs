using AutoMapper;
using CleanArchitectureWebApi.Application.Features.Customers.Commands.CreateCustomer;
using CleanArchitectureWebApi.Application.Features.Customers.Commands.UpdateCustomer;
using CleanArchitectureWebApi.Application.Features.Customers.Dtos;
using CleanArchitectureWebApi.Domain.Entities;

namespace CleanArchitectureWebApi.Application.Mappings;

public class CustomerProfile : Profile
{
    public CustomerProfile()
    {
        CreateMap<Customer, CustomerDto>().ReverseMap();
        CreateMap<CreateCustomerCommand, Customer>();
        CreateMap<UpdateCustomerCommand, Customer>();
    }
}
