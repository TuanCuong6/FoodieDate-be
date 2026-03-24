namespace FoodieDatePlanner.Application.DTOs.Plan
{
    public class PlanDto
    {
        public int Id { get; set; }
        public int CoupleId { get; set; }
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public string? RestaurantAddress { get; set; }
        public string? RestaurantPhone { get; set; }
        public DateTime PlanDate { get; set; }
        public string? PlanTime { get; set; }
        public string? Notes { get; set; }
        public string Status { get; set; } = "Upcoming"; // Upcoming, Completed, Cancelled
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
