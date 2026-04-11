namespace FoodieDatePlanner.Domain.Enums;

/// <summary>
/// Trạng thái của cặp đôi
/// </summary>
public enum CoupleStatus
{
    /// <summary>
    /// Đang chờ xác nhận từ đối phương
    /// </summary>
    Pending = 0,
    
    /// <summary>
    /// Đã được xác nhận, đang hoạt động
    /// </summary>
    Active = 1,
    
    /// <summary>
    /// Đã bị từ chối
    /// </summary>
    Rejected = 2
}
