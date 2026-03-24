using System.ComponentModel.DataAnnotations;

namespace FoodieDatePlanner.Application.DTOs.Plan
{
    public class UpdatePlanDto
    {
        public DateTime? PlanDate { get; set; }

        public string? PlanTime { get; set; }

        [MaxLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự")]
        public string? Notes { get; set; }

        [RegularExpression("^(Upcoming|Completed|Cancelled)$", ErrorMessage = "Status không hợp lệ")]
        public string? Status { get; set; }
    }
}
