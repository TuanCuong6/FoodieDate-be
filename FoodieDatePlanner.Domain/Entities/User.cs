namespace FoodieDatePlanner.Domain.Entities;

/// <summary>
/// Entity đại diện cho người dùng
/// </summary>
public class User : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // Hashed password
    
    // Navigation properties
    public virtual ICollection<Couple> CouplesAsUser1 { get; set; } = new List<Couple>();
    public virtual ICollection<Couple> CouplesAsUser2 { get; set; } = new List<Couple>();
    public virtual ICollection<Restaurant> CreatedRestaurants { get; set; } = new List<Restaurant>();
    public virtual ICollection<Plan> CreatedPlans { get; set; } = new List<Plan>();
}
