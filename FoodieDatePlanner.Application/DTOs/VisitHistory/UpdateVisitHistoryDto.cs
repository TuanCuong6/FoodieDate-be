using System.ComponentModel.DataAnnotations;

namespace FoodieDatePlanner.Application.DTOs.VisitHistory;

public class UpdateVisitHistoryDto
{
    [Required]
    public DateTime VisitDate { get; set; }
    
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
    public int? Rating { get; set; }
    
    [MaxLength(1000)]
    public string? Review { get; set; }
    
    [MaxLength(500)]
    public string? Notes { get; set; }
    
    [MaxLength(500)]
    public string? PhotoUrl { get; set; }
}
