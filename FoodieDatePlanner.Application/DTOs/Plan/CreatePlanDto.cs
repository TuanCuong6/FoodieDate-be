using System.ComponentModel.DataAnnotations;

namespace FoodieDatePlanner.Application.DTOs.Plan
{
    public class CreatePlanDto
    {
        [Required(ErrorMessage = "CoupleId là bắt buộc")]
        public int CoupleId { get; set; }

        [Required(ErrorMessage = "RestaurantId là bắt buộc")]
        public int RestaurantId { get; set; }

        [Required(ErrorMessage = "Ngày hẹn là bắt buộc")]
        public DateTime PlanDate { get; set; }

        public string? PlanTime { get; set; }

        [MaxLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự")]
        public string? Notes { get; set; }

        public int CreatedBy { get; set; }
    }
}
