using AutoMapper;
using FoodieDatePlanner.Application.DTOs.Restaurant;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Enums;
using FoodieDatePlanner.Domain.Exceptions;

namespace FoodieDatePlanner.Application.Services;

public class RestaurantService : IRestaurantService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RestaurantService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<RestaurantDto>> GetRestaurantsAsync(int coupleId, 
        int? areaId = null, RestaurantStatus? status = null, 
        CancellationToken cancellationToken = default)
    {
        var restaurants = await _unitOfWork.Restaurants.GetWithAreaInfoAsync(
            coupleId, areaId, status, cancellationToken);
        return _mapper.Map<IEnumerable<RestaurantDto>>(restaurants);
    }

    public async Task<RestaurantDto> GetRestaurantByIdAsync(int id, 
        CancellationToken cancellationToken = default)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id, cancellationToken);
        if (restaurant == null)
            throw new NotFoundException(nameof(Restaurant), id);
        
        return _mapper.Map<RestaurantDto>(restaurant);
    }

    public async Task<RestaurantDto> CreateRestaurantAsync(CreateRestaurantDto dto, 
        CancellationToken cancellationToken = default)
    {
        // Validate area exists
        var area = await _unitOfWork.Areas.GetByIdAsync(dto.AreaId, cancellationToken);
        if (area == null)
            throw new NotFoundException(nameof(Area), dto.AreaId);
        
        if (area.CoupleId != dto.CoupleId)
            throw new ValidationException("Khu vực không thuộc về cặp đôi này");

        var restaurant = _mapper.Map<Restaurant>(dto);
        await _unitOfWork.Restaurants.AddAsync(restaurant, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<RestaurantDto>(restaurant);
    }

    public async Task<RestaurantDto> UpdateRestaurantAsync(int id, UpdateRestaurantDto dto, 
        CancellationToken cancellationToken = default)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id, cancellationToken);
        if (restaurant == null)
            throw new NotFoundException(nameof(Restaurant), id);

        if (dto.AreaId.HasValue && dto.AreaId.Value != restaurant.AreaId)
        {
            var area = await _unitOfWork.Areas.GetByIdAsync(dto.AreaId.Value, cancellationToken);
            if (area == null)
                throw new NotFoundException(nameof(Area), dto.AreaId.Value);
            
            if (area.CoupleId != restaurant.CoupleId)
                throw new ValidationException("Khu vực không thuộc về cặp đôi này");
            
            restaurant.AreaId = dto.AreaId.Value;
        }

        _mapper.Map(dto, restaurant);
        await _unitOfWork.Restaurants.UpdateAsync(restaurant, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<RestaurantDto>(restaurant);
    }

    public async Task DeleteRestaurantAsync(int id, CancellationToken cancellationToken = default)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id, cancellationToken);
        if (restaurant == null)
            throw new NotFoundException(nameof(Restaurant), id);

        await _unitOfWork.Restaurants.DeleteAsync(restaurant, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
