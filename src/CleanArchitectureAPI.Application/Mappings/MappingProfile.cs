namespace CleanArchitectureAPI.Application.Mappings;

using AutoMapper;
using CleanArchitectureAPI.Application.DTOs;
using CleanArchitectureAPI.Domain.Entities;

/// <summary>
/// AutoMapper configuration
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<User, UserDto>().ReverseMap();
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();

        // Product mappings
        CreateMap<Product, ProductDto>().ReverseMap();
    }
}
