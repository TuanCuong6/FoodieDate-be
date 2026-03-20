using AutoMapper;
using FoodieDatePlanner.Application.DTOs.Area;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Exceptions;

namespace FoodieDatePlanner.Application.Services;

/// <summary>
/// Service xử lý business logic cho Area - tuân theo Single Responsibility
/// </summary>
public class AreaService : IAreaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AreaService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AreaDto>> GetAreasByCoupleAsync(int coupleId, 
        CancellationToken cancellationToken = default)
    {
        var areas = await _unitOfWork.Areas.GetByCoupleIdAsync(coupleId, cancellationToken);
        return _mapper.Map<IEnumerable<AreaDto>>(areas);
    }

    public async Task<AreaDto> GetAreaByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var area = await _unitOfWork.Areas.GetByIdAsync(id, cancellationToken);
        if (area == null)
            throw new NotFoundException(nameof(Area), id);
        
        return _mapper.Map<AreaDto>(area);
    }

    public async Task<AreaDto> CreateAreaAsync(CreateAreaDto dto, CancellationToken cancellationToken = default)
    {
        // Kiểm tra trùng tên
        var existing = await _unitOfWork.Areas.GetByNameAndCoupleAsync(dto.Name, dto.CoupleId, cancellationToken);
        if (existing != null)
            throw new ValidationException($"Khu vực '{dto.Name}' đã tồn tại");

        var area = _mapper.Map<Area>(dto);
        await _unitOfWork.Areas.AddAsync(area, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AreaDto>(area);
    }

    public async Task<AreaDto> UpdateAreaAsync(int id, UpdateAreaDto dto, CancellationToken cancellationToken = default)
    {
        var area = await _unitOfWork.Areas.GetByIdAsync(id, cancellationToken);
        if (area == null)
            throw new NotFoundException(nameof(Area), id);

        if (!string.IsNullOrEmpty(dto.Name) && dto.Name != area.Name)
        {
            var existing = await _unitOfWork.Areas.GetByNameAndCoupleAsync(dto.Name, area.CoupleId, cancellationToken);
            if (existing != null && existing.Id != id)
                throw new ValidationException($"Khu vực '{dto.Name}' đã tồn tại");
            
            area.Name = dto.Name;
        }

        await _unitOfWork.Areas.UpdateAsync(area, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AreaDto>(area);
    }

    public async Task DeleteAreaAsync(int id, CancellationToken cancellationToken = default)
    {
        var area = await _unitOfWork.Areas.GetByIdAsync(id, cancellationToken);
        if (area == null)
            throw new NotFoundException(nameof(Area), id);

        // Kiểm tra có restaurant nào không
        var hasRestaurants = await _unitOfWork.Restaurants.ExistsAsync(
            r => r.AreaId == id, cancellationToken);
        
        if (hasRestaurants)
            throw new ValidationException("Không thể xóa khu vực này vì còn quán ăn trong khu vực");

        await _unitOfWork.Areas.DeleteAsync(area, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
