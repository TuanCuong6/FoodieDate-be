using AutoMapper;
using FoodieDatePlanner.Application.DTOs.Area;
using FoodieDatePlanner.Application.DTOs.Restaurant;
using FoodieDatePlanner.Domain.Entities;

namespace FoodieDatePlanner.Application.Mappings;

/// <summary>
/// AutoMapper profile cho mapping giữa Entities và DTOs
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Area mappings
        CreateMap<Area, AreaDto>();
        CreateMap<CreateAreaDto, Area>();
        CreateMap<UpdateAreaDto, Area>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Restaurant mappings
        CreateMap<Restaurant, RestaurantDto>()
            .ForMember(dest => dest.AreaName, opt => opt.MapFrom(src => src.Area.Name));
        CreateMap<CreateRestaurantDto, Restaurant>();
        CreateMap<UpdateRestaurantDto, Restaurant>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}
