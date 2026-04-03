using FoodieDatePlanner.Application.DTOs.Plan;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Interfaces;

namespace FoodieDatePlanner.Application.Services
{
    public class PlanService : IPlanService
    {
        private readonly Domain.Interfaces.IPlanRepository _planRepository;
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly ICoupleRepository _coupleRepository;

        public PlanService(
            Domain.Interfaces.IPlanRepository planRepository,
            IRestaurantRepository restaurantRepository,
            ICoupleRepository coupleRepository)
        {
            _planRepository = planRepository;
            _restaurantRepository = restaurantRepository;
            _coupleRepository = coupleRepository;
        }

        public async Task<PlanDto?> GetPlanByIdAsync(int id)
        {
            var plan = await _planRepository.GetByIdAsync(id);
            return plan != null ? await MapToDtoAsync(plan) : null;
        }

        public async Task<IEnumerable<PlanDto>> GetPlansByCoupleIdAsync(int coupleId, string? status = null)
        {
            IEnumerable<Plan> plans;

            if (!string.IsNullOrEmpty(status))
            {
                var planStatus = status switch
                {
                    "Upcoming" => Domain.Enums.PlanStatus.SapDi,
                    "Completed" => Domain.Enums.PlanStatus.DaDi,
                    "Cancelled" => Domain.Enums.PlanStatus.Huy,
                    _ => Domain.Enums.PlanStatus.SapDi
                };
                plans = await _planRepository.GetByStatusAsync(coupleId, planStatus);
            }
            else
            {
                plans = await _planRepository.GetByCoupleIdAsync(coupleId);
            }

            var dtos = new List<PlanDto>();
            foreach (var plan in plans)
            {
                dtos.Add(await MapToDtoAsync(plan));
            }
            return dtos;
        }

        public async Task<IEnumerable<PlanDto>> GetUpcomingPlansAsync(int coupleId)
        {
            var plans = await _planRepository.GetUpcomingPlansAsync(coupleId);
            var dtos = new List<PlanDto>();
            foreach (var plan in plans)
            {
                dtos.Add(await MapToDtoAsync(plan));
            }
            return dtos;
        }

        public async Task<IEnumerable<PlanDto>> GetPlansByDateRangeAsync(int coupleId, DateTime startDate, DateTime endDate)
        {
            var plans = await _planRepository.GetByDateRangeAsync(coupleId, startDate, endDate);
            var dtos = new List<PlanDto>();
            foreach (var plan in plans)
            {
                dtos.Add(await MapToDtoAsync(plan));
            }
            return dtos;
        }

        public async Task<PlanDto> CreatePlanAsync(CreatePlanDto dto)
        {
            // Validate couple exists
            var couple = await _coupleRepository.GetByIdAsync(dto.CoupleId);
            if (couple == null)
                throw new ArgumentException("Cặp đôi không tồn tại");

            // Validate restaurant exists
            var restaurant = await _restaurantRepository.GetByIdAsync(dto.RestaurantId);
            if (restaurant == null)
                throw new ArgumentException("Quán ăn không tồn tại");

            // Validate restaurant belongs to couple
            if (restaurant.CoupleId != dto.CoupleId)
                throw new ArgumentException("Quán ăn không thuộc về cặp đôi này");

            // Validate plan date is not in the past
            if (dto.PlanDate.Date < DateTime.Today)
                throw new ArgumentException("Ngày hẹn không thể là ngày trong quá khứ");

            // Parse time string to TimeSpan if provided
            TimeSpan? planTime = null;
            if (!string.IsNullOrEmpty(dto.PlanTime))
            {
                if (TimeSpan.TryParse(dto.PlanTime, out var parsedTime))
                {
                    planTime = parsedTime;
                }
            }

            var plan = new Plan
            {
                CoupleId = dto.CoupleId,
                RestaurantId = dto.RestaurantId,
                PlanDate = dto.PlanDate,
                PlanTime = planTime,
                Notes = dto.Notes,
                Status = Domain.Enums.PlanStatus.SapDi,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.UtcNow
            };

            var createdPlan = await _planRepository.AddAsync(plan);
            return await MapToDtoAsync(createdPlan);
        }

        public async Task<PlanDto?> UpdatePlanAsync(int id, UpdatePlanDto dto)
        {
            var plan = await _planRepository.GetByIdAsync(id);
            if (plan == null)
                return null;

            // Update only provided fields
            if (dto.PlanDate.HasValue)
            {
                if (dto.PlanDate.Value.Date < DateTime.Today)
                    throw new ArgumentException("Ngày hẹn không thể là ngày trong quá khứ");
                
                plan.PlanDate = dto.PlanDate.Value;
            }

            if (dto.PlanTime != null)
            {
                if (TimeSpan.TryParse(dto.PlanTime, out var parsedTime))
                {
                    plan.PlanTime = parsedTime;
                }
            }

            if (dto.Notes != null)
                plan.Notes = dto.Notes;

            if (!string.IsNullOrEmpty(dto.Status))
            {
                plan.Status = dto.Status switch
                {
                    "Upcoming" => Domain.Enums.PlanStatus.SapDi,
                    "Completed" => Domain.Enums.PlanStatus.DaDi,
                    "Cancelled" => Domain.Enums.PlanStatus.Huy,
                    _ => plan.Status
                };
            }

            var updatedPlan = await _planRepository.UpdateAsync(plan);
            return await MapToDtoAsync(updatedPlan);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _planRepository.DeleteAsync(id);
        }

        public async Task<PlanDto?> MarkAsCompletedAsync(int id)
        {
            var plan = await _planRepository.GetByIdAsync(id);
            if (plan == null)
                return null;

            plan.Status = Domain.Enums.PlanStatus.DaDi;
            var updatedPlan = await _planRepository.UpdateAsync(plan);
            return await MapToDtoAsync(updatedPlan);
        }

        public async Task<PlanDto?> MarkAsCancelledAsync(int id)
        {
            var plan = await _planRepository.GetByIdAsync(id);
            if (plan == null)
                return null;

            plan.Status = Domain.Enums.PlanStatus.Huy;
            var updatedPlan = await _planRepository.UpdateAsync(plan);
            return await MapToDtoAsync(updatedPlan);
        }

        public async Task<int?> RandomRestaurantAsync(int coupleId)
        {
            // Get all "MuonAn" restaurants for this couple
            var restaurants = await _restaurantRepository.GetByCoupleIdAsync(coupleId);
            var wantToEatRestaurants = restaurants
                .Where(r => r.Status == Domain.Enums.RestaurantStatus.MuonAn)
                .ToList();

            if (!wantToEatRestaurants.Any())
                return null;

            // Random select one
            var random = new Random();
            var randomIndex = random.Next(wantToEatRestaurants.Count);
            return wantToEatRestaurants[randomIndex].Id;
        }

        public async Task<bool> DeletePlanAsync(int id)
        {
            return await _planRepository.DeleteAsync(id);
        }

        private async Task<PlanDto> MapToDtoAsync(Plan plan)
        {
            // Load restaurant data separately
            var restaurant = await _restaurantRepository.GetByIdAsync(plan.RestaurantId);
            
            return new PlanDto
            {
                Id = plan.Id,
                CoupleId = plan.CoupleId,
                RestaurantId = plan.RestaurantId,
                RestaurantName = restaurant?.Name ?? string.Empty,
                RestaurantAddress = restaurant?.Address,
                RestaurantPhone = restaurant?.Phone,
                PlanDate = plan.PlanDate,
                PlanTime = plan.PlanTime?.ToString(@"hh\:mm"),
                Notes = plan.Notes,
                Status = plan.Status switch
                {
                    Domain.Enums.PlanStatus.SapDi => "Upcoming",
                    Domain.Enums.PlanStatus.DaDi => "Completed",
                    Domain.Enums.PlanStatus.Huy => "Cancelled",
                    _ => "Upcoming"
                },
                CreatedAt = plan.CreatedAt,
                UpdatedAt = plan.UpdatedAt
            };
        }
    }
}
