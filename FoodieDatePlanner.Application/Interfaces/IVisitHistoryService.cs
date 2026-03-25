using FoodieDatePlanner.Application.DTOs.Common;
using FoodieDatePlanner.Application.DTOs.VisitHistory;

namespace FoodieDatePlanner.Application.Interfaces;

public interface IVisitHistoryService
{
    Task<ApiResponse<IEnumerable<VisitHistoryDto>>> GetAllAsync();
    Task<ApiResponse<VisitHistoryDto>> GetByIdAsync(int id);
    Task<ApiResponse<IEnumerable<VisitHistoryDto>>> GetByCoupleIdAsync(int coupleId);
    Task<ApiResponse<IEnumerable<VisitHistoryDto>>> GetByRestaurantIdAsync(int restaurantId);
    Task<ApiResponse<IEnumerable<VisitHistoryDto>>> GetRecentVisitsAsync(int coupleId, int count = 10);
    Task<ApiResponse<VisitHistoryDto>> CreateAsync(CreateVisitHistoryDto dto);
    Task<ApiResponse<VisitHistoryDto>> UpdateAsync(int id, UpdateVisitHistoryDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
