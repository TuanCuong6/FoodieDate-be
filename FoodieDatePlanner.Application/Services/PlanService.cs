using AutoMapper;
using FoodieDatePlanner.Application.DTOs.Plan;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Enums;
using FoodieDatePlanner.Domain.Exceptions;

namespace FoodieDatePlanner.Application.Services;

public class PlanService : IPlanService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PlanService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PlanDto>> GetPlansByCoupleAsync(int coupleId, CancellationToken cancellationToken = default)
    {
        var plans = await _unitOfWork.Plans.GetByCoupleIdAsync(coupleId, cancellationToken);
        return _mapper.Map<IEnumerable<PlanDto>>(plans);
    }

    public async Task<IEnumerable<PlanDto>> GetPlansByDateRangeAsync(int coupleId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        var plans = await _unitOfWork.Plans.GetByDateRangeAsync(coupleId, startDate, endDate, cancellationToken);
        return _mapper.Map<IEnumerable<PlanDto>>(plans);
    }

    public async Task<PlanDto> GetPlanByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var plan = await _unitOfWork.Plans.GetByIdWithDetailsAsync(id, cancellationToken);
        if (plan == null)
            throw new NotFoundException(nameof(Plan), id);

        return _mapper.Map<PlanDto>(plan);
    }

    public async Task<PlanDto> CreatePlanAsync(int coupleId, int userId, CreatePlanDto dto, CancellationToken cancellationToken = default)
    {
        // Kiểm tra restaurant tồn tại
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(dto.RestaurantId, cancellationToken);
        if (restaurant == null)
            throw new NotFoundException(nameof(Restaurant), dto.RestaurantId);

        if (restaurant.CoupleId != coupleId)
            throw new ValidationException("Quán ăn không thuộc về cặp đôi này");

        var plan = new Plan
        {
            CoupleId = coupleId,
            RestaurantId = dto.RestaurantId,
            PlanDate = dto.PlanDate,
            PlanTime = dto.PlanTime,
            Notes = dto.Notes,
            CreatedBy = userId,
            Status = PlanStatus.SapDi
        };

        await _unitOfWork.Plans.AddAsync(plan, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetPlanByIdAsync(plan.Id, cancellationToken);
    }

    public async Task<PlanDto> UpdatePlanAsync(int id, UpdatePlanDto dto, CancellationToken cancellationToken = default)
    {
        var plan = await _unitOfWork.Plans.GetByIdAsync(id, cancellationToken);
        if (plan == null)
            throw new NotFoundException(nameof(Plan), id);

        if (dto.PlanDate.HasValue)
            plan.PlanDate = dto.PlanDate.Value;

        if (dto.PlanTime.HasValue)
            plan.PlanTime = dto.PlanTime.Value;

        if (dto.Status.HasValue)
            plan.Status = dto.Status.Value;

        if (dto.Notes != null)
            plan.Notes = dto.Notes;

        await _unitOfWork.Plans.UpdateAsync(plan, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetPlanByIdAsync(id, cancellationToken);
    }

    public async Task DeletePlanAsync(int id, CancellationToken cancellationToken = default)
    {
        var plan = await _unitOfWork.Plans.GetByIdAsync(id, cancellationToken);
        if (plan == null)
            throw new NotFoundException(nameof(Plan), id);

        await _unitOfWork.Plans.DeleteAsync(plan, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PlanDto> MarkAsCompletedAsync(int id, CancellationToken cancellationToken = default)
    {
        var plan = await _unitOfWork.Plans.GetByIdAsync(id, cancellationToken);
        if (plan == null)
            throw new NotFoundException(nameof(Plan), id);

        plan.Status = PlanStatus.DaDi;

        // Cập nhật LastVisitDate của restaurant
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(plan.RestaurantId, cancellationToken);
        if (restaurant != null)
        {
            restaurant.LastVisitDate = DateTime.UtcNow;
            restaurant.Status = RestaurantStatus.DaAn;
            await _unitOfWork.Restaurants.UpdateAsync(restaurant, cancellationToken);
        }

        await _unitOfWork.Plans.UpdateAsync(plan, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetPlanByIdAsync(id, cancellationToken);
    }
}
