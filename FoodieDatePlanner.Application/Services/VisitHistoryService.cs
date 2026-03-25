using FoodieDatePlanner.Application.DTOs.Common;
using FoodieDatePlanner.Application.DTOs.VisitHistory;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Interfaces;

namespace FoodieDatePlanner.Application.Services;

public class VisitHistoryService : IVisitHistoryService
{
    private readonly IVisitHistoryRepository _visitHistoryRepository;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly ICoupleRepository _coupleRepository;

    public VisitHistoryService(
        IVisitHistoryRepository visitHistoryRepository,
        IRestaurantRepository restaurantRepository,
        ICoupleRepository coupleRepository)
    {
        _visitHistoryRepository = visitHistoryRepository;
        _restaurantRepository = restaurantRepository;
        _coupleRepository = coupleRepository;
    }

    public async Task<ApiResponse<IEnumerable<VisitHistoryDto>>> GetAllAsync()
    {
        var visits = await _visitHistoryRepository.GetAllAsync();
        var dtos = visits.Select(MapToDto);
        return ApiResponse<IEnumerable<VisitHistoryDto>>.SuccessResponse(dtos);
    }

    public async Task<ApiResponse<VisitHistoryDto>> GetByIdAsync(int id)
    {
        var visit = await _visitHistoryRepository.GetByIdAsync(id);
        if (visit == null)
            return ApiResponse<VisitHistoryDto>.ErrorResponse("Visit history not found");

        return ApiResponse<VisitHistoryDto>.SuccessResponse(MapToDto(visit));
    }

    public async Task<ApiResponse<IEnumerable<VisitHistoryDto>>> GetByCoupleIdAsync(int coupleId)
    {
        // Validate couple exists
        if (!await _coupleRepository.ExistsAsync(c => c.Id == coupleId))
            return ApiResponse<IEnumerable<VisitHistoryDto>>.ErrorResponse("Couple not found");

        var visits = await _visitHistoryRepository.GetByCoupleIdAsync(coupleId);
        var dtos = visits.Select(MapToDto);
        return ApiResponse<IEnumerable<VisitHistoryDto>>.SuccessResponse(dtos);
    }

    public async Task<ApiResponse<IEnumerable<VisitHistoryDto>>> GetByRestaurantIdAsync(int restaurantId)
    {
        // Validate restaurant exists
        if (!await _restaurantRepository.ExistsAsync(r => r.Id == restaurantId))
            return ApiResponse<IEnumerable<VisitHistoryDto>>.ErrorResponse("Restaurant not found");

        var visits = await _visitHistoryRepository.GetByRestaurantIdAsync(restaurantId);
        var dtos = visits.Select(MapToDto);
        return ApiResponse<IEnumerable<VisitHistoryDto>>.SuccessResponse(dtos);
    }

    public async Task<ApiResponse<IEnumerable<VisitHistoryDto>>> GetRecentVisitsAsync(int coupleId, int count = 10)
    {
        // Validate couple exists
        if (!await _coupleRepository.ExistsAsync(c => c.Id == coupleId))
            return ApiResponse<IEnumerable<VisitHistoryDto>>.ErrorResponse("Couple not found");

        if (count <= 0 || count > 100)
            return ApiResponse<IEnumerable<VisitHistoryDto>>.ErrorResponse("Count must be between 1 and 100");

        var visits = await _visitHistoryRepository.GetRecentVisitsAsync(coupleId, count);
        var dtos = visits.Select(MapToDto);
        return ApiResponse<IEnumerable<VisitHistoryDto>>.SuccessResponse(dtos);
    }

    public async Task<ApiResponse<VisitHistoryDto>> CreateAsync(CreateVisitHistoryDto dto)
    {
        // Validate couple exists
        if (!await _coupleRepository.ExistsAsync(c => c.Id == dto.CoupleId))
            return ApiResponse<VisitHistoryDto>.ErrorResponse("Couple not found");

        // Validate restaurant exists
        var restaurant = await _restaurantRepository.GetByIdAsync(dto.RestaurantId);
        if (restaurant == null)
            return ApiResponse<VisitHistoryDto>.ErrorResponse("Restaurant not found");

        // Validate restaurant belongs to couple
        if (restaurant.CoupleId != dto.CoupleId)
            return ApiResponse<VisitHistoryDto>.ErrorResponse("Restaurant does not belong to this couple");

        // Validate visit date
        if (dto.VisitDate > DateTime.UtcNow)
            return ApiResponse<VisitHistoryDto>.ErrorResponse("Visit date cannot be in the future");

        var visitHistory = new VisitHistory
        {
            CoupleId = dto.CoupleId,
            RestaurantId = dto.RestaurantId,
            VisitDate = dto.VisitDate,
            Rating = dto.Rating,
            Review = dto.Review,
            Notes = dto.Notes,
            PhotoUrl = dto.PhotoUrl
        };

        var created = await _visitHistoryRepository.CreateAsync(visitHistory);
        
        // Update restaurant's LastVisitDate
        restaurant.LastVisitDate = dto.VisitDate;
        await _restaurantRepository.UpdateAsync(restaurant);

        return ApiResponse<VisitHistoryDto>.SuccessResponse(MapToDto(created), "Visit history created successfully");
    }

    public async Task<ApiResponse<VisitHistoryDto>> UpdateAsync(int id, UpdateVisitHistoryDto dto)
    {
        var visitHistory = await _visitHistoryRepository.GetByIdAsync(id);
        if (visitHistory == null)
            return ApiResponse<VisitHistoryDto>.ErrorResponse("Visit history not found");

        // Validate visit date
        if (dto.VisitDate > DateTime.UtcNow)
            return ApiResponse<VisitHistoryDto>.ErrorResponse("Visit date cannot be in the future");

        visitHistory.VisitDate = dto.VisitDate;
        visitHistory.Rating = dto.Rating;
        visitHistory.Review = dto.Review;
        visitHistory.Notes = dto.Notes;
        visitHistory.PhotoUrl = dto.PhotoUrl;

        var updated = await _visitHistoryRepository.UpdateAsync(visitHistory);
        return ApiResponse<VisitHistoryDto>.SuccessResponse(MapToDto(updated), "Visit history updated successfully");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        if (!await _visitHistoryRepository.ExistsAsync(id))
            return ApiResponse<bool>.ErrorResponse("Visit history not found");

        var result = await _visitHistoryRepository.DeleteAsync(id);
        return result
            ? ApiResponse<bool>.SuccessResponse(true, "Visit history deleted successfully")
            : ApiResponse<bool>.ErrorResponse("Failed to delete visit history");
    }

    private static VisitHistoryDto MapToDto(VisitHistory visit)
    {
        return new VisitHistoryDto
        {
            Id = visit.Id,
            CoupleId = visit.CoupleId,
            RestaurantId = visit.RestaurantId,
            RestaurantName = visit.Restaurant.Name,
            RestaurantAddress = visit.Restaurant.Address,
            AreaName = visit.Restaurant.Area.Name,
            VisitDate = visit.VisitDate,
            Rating = visit.Rating,
            Review = visit.Review,
            Notes = visit.Notes,
            PhotoUrl = visit.PhotoUrl,
            CreatedAt = visit.CreatedAt,
            UpdatedAt = visit.UpdatedAt
        };
    }
}
