using FoodieDatePlanner.Application.DTOs.Common;
using FoodieDatePlanner.Application.DTOs.Plan;
using FoodieDatePlanner.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodieDatePlanner.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlansController : ControllerBase
    {
        private readonly IPlanService _planService;
        private readonly ILogger<PlansController> _logger;

        public PlansController(IPlanService planService, ILogger<PlansController> logger)
        {
            _planService = planService;
            _logger = logger;
        }

        /// <summary>
        /// Lấy chi tiết lịch hẹn theo ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<PlanDto>>> GetPlanById(int id)
        {
            try
            {
                var plan = await _planService.GetPlanByIdAsync(id);
                if (plan == null)
                {
                    return NotFound(new ApiResponse<PlanDto>
                    {
                        Success = false,
                        Message = "Không tìm thấy lịch hẹn"
                    });
                }

                return Ok(new ApiResponse<PlanDto>
                {
                    Success = true,
                    Data = plan,
                    Message = "Lấy thông tin lịch hẹn thành công"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting plan by id {Id}", id);
                return StatusCode(500, new ApiResponse<PlanDto>
                {
                    Success = false,
                    Message = "Đã có lỗi xảy ra khi lấy thông tin lịch hẹn"
                });
            }
        }

        /// <summary>
        /// Lấy danh sách lịch hẹn của cặp đôi
        /// </summary>
        [HttpGet("couple/{coupleId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<PlanDto>>>> GetPlansByCoupleId(
            int coupleId, 
            [FromQuery] string? status = null)
        {
            try
            {
                var plans = await _planService.GetPlansByCoupleIdAsync(coupleId, status);
                return Ok(new ApiResponse<IEnumerable<PlanDto>>
                {
                    Success = true,
                    Data = plans,
                    Message = "Lấy danh sách lịch hẹn thành công"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting plans for couple {CoupleId}", coupleId);
                return StatusCode(500, new ApiResponse<IEnumerable<PlanDto>>
                {
                    Success = false,
                    Message = "Đã có lỗi xảy ra khi lấy danh sách lịch hẹn"
                });
            }
        }

        /// <summary>
        /// Lấy danh sách lịch hẹn sắp tới
        /// </summary>
        [HttpGet("couple/{coupleId}/upcoming")]
        public async Task<ActionResult<ApiResponse<IEnumerable<PlanDto>>>> GetUpcomingPlans(int coupleId)
        {
            try
            {
                var plans = await _planService.GetUpcomingPlansAsync(coupleId);
                return Ok(new ApiResponse<IEnumerable<PlanDto>>
                {
                    Success = true,
                    Data = plans,
                    Message = "Lấy danh sách lịch hẹn sắp tới thành công"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting upcoming plans for couple {CoupleId}", coupleId);
                return StatusCode(500, new ApiResponse<IEnumerable<PlanDto>>
                {
                    Success = false,
                    Message = "Đã có lỗi xảy ra khi lấy danh sách lịch hẹn"
                });
            }
        }

        /// <summary>
        /// Lấy lịch hẹn theo khoảng thời gian
        /// </summary>
        [HttpGet("couple/{coupleId}/date-range")]
        public async Task<ActionResult<ApiResponse<IEnumerable<PlanDto>>>> GetPlansByDateRange(
            int coupleId,
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            try
            {
                var plans = await _planService.GetPlansByDateRangeAsync(coupleId, startDate, endDate);
                return Ok(new ApiResponse<IEnumerable<PlanDto>>
                {
                    Success = true,
                    Data = plans,
                    Message = "Lấy danh sách lịch hẹn thành công"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting plans by date range for couple {CoupleId}", coupleId);
                return StatusCode(500, new ApiResponse<IEnumerable<PlanDto>>
                {
                    Success = false,
                    Message = "Đã có lỗi xảy ra khi lấy danh sách lịch hẹn"
                });
            }
        }

        /// <summary>
        /// Tạo lịch hẹn mới
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<PlanDto>>> CreatePlan([FromBody] CreatePlanDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new ApiResponse<PlanDto>
                    {
                        Success = false,
                        Message = "Dữ liệu không hợp lệ"
                    });
                }

                var plan = await _planService.CreatePlanAsync(dto);
                return CreatedAtAction(
                    nameof(GetPlanById),
                    new { id = plan.Id },
                    new ApiResponse<PlanDto>
                    {
                        Success = true,
                        Data = plan,
                        Message = "Tạo lịch hẹn thành công"
                    });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<PlanDto>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating plan");
                return StatusCode(500, new ApiResponse<PlanDto>
                {
                    Success = false,
                    Message = "Đã có lỗi xảy ra khi tạo lịch hẹn"
                });
            }
        }

        /// <summary>
        /// Cập nhật lịch hẹn
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<PlanDto>>> UpdatePlan(int id, [FromBody] UpdatePlanDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new ApiResponse<PlanDto>
                    {
                        Success = false,
                        Message = "Dữ liệu không hợp lệ"
                    });
                }

                var plan = await _planService.UpdatePlanAsync(id, dto);
                if (plan == null)
                {
                    return NotFound(new ApiResponse<PlanDto>
                    {
                        Success = false,
                        Message = "Không tìm thấy lịch hẹn"
                    });
                }

                return Ok(new ApiResponse<PlanDto>
                {
                    Success = true,
                    Data = plan,
                    Message = "Cập nhật lịch hẹn thành công"
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<PlanDto>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating plan {Id}", id);
                return StatusCode(500, new ApiResponse<PlanDto>
                {
                    Success = false,
                    Message = "Đã có lỗi xảy ra khi cập nhật lịch hẹn"
                });
            }
        }

        /// <summary>
        /// Xóa lịch hẹn
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeletePlan(int id)
        {
            try
            {
                var result = await _planService.DeletePlanAsync(id);
                if (!result)
                {
                    return NotFound(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Không tìm thấy lịch hẹn"
                    });
                }

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Xóa lịch hẹn thành công"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting plan {Id}", id);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Đã có lỗi xảy ra khi xóa lịch hẹn"
                });
            }
        }

        /// <summary>
        /// Đánh dấu lịch hẹn đã hoàn thành
        /// </summary>
        [HttpPost("{id}/complete")]
        public async Task<ActionResult<ApiResponse<PlanDto>>> MarkAsCompleted(int id)
        {
            try
            {
                var plan = await _planService.MarkAsCompletedAsync(id);
                if (plan == null)
                {
                    return NotFound(new ApiResponse<PlanDto>
                    {
                        Success = false,
                        Message = "Không tìm thấy lịch hẹn"
                    });
                }

                return Ok(new ApiResponse<PlanDto>
                {
                    Success = true,
                    Data = plan,
                    Message = "Đánh dấu hoàn thành thành công"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking plan {Id} as completed", id);
                return StatusCode(500, new ApiResponse<PlanDto>
                {
                    Success = false,
                    Message = "Đã có lỗi xảy ra"
                });
            }
        }

        /// <summary>
        /// Đánh dấu lịch hẹn đã hủy
        /// </summary>
        [HttpPost("{id}/cancel")]
        public async Task<ActionResult<ApiResponse<PlanDto>>> MarkAsCancelled(int id)
        {
            try
            {
                var plan = await _planService.MarkAsCancelledAsync(id);
                if (plan == null)
                {
                    return NotFound(new ApiResponse<PlanDto>
                    {
                        Success = false,
                        Message = "Không tìm thấy lịch hẹn"
                    });
                }

                return Ok(new ApiResponse<PlanDto>
                {
                    Success = true,
                    Data = plan,
                    Message = "Hủy lịch hẹn thành công"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking plan {Id} as cancelled", id);
                return StatusCode(500, new ApiResponse<PlanDto>
                {
                    Success = false,
                    Message = "Đã có lỗi xảy ra"
                });
            }
        }

        /// <summary>
        /// Random một quán từ danh sách "Muốn ăn"
        /// </summary>
        [HttpPost("couple/{coupleId}/random")]
        public async Task<ActionResult<ApiResponse<int>>> RandomRestaurant(int coupleId)
        {
            try
            {
                var restaurantId = await _planService.RandomRestaurantAsync(coupleId);
                if (restaurantId == null)
                {
                    return NotFound(new ApiResponse<int>
                    {
                        Success = false,
                        Message = "Không có quán nào trong danh sách 'Muốn ăn'"
                    });
                }

                return Ok(new ApiResponse<int>
                {
                    Success = true,
                    Data = restaurantId.Value,
                    Message = "Random quán thành công"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error random restaurant for couple {CoupleId}", coupleId);
                return StatusCode(500, new ApiResponse<int>
                {
                    Success = false,
                    Message = "Đã có lỗi xảy ra"
                });
            }
        }
    }
}
