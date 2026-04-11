using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FoodieDatePlanner.Infrastructure.Entities.Generated;

[Table("couples")]
[Index("User1Id", Name = "IX_couples_user1_id")]
[Index("User2Id", Name = "IX_couples_user2_id")]
public partial class Couple
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user1_id")]
    public int User1Id { get; set; }

    [Column("user2_id")]
    public int User2Id { get; set; }

    [Column("couple_name")]
    [StringLength(100)]
    public string? CoupleName { get; set; }

    [Column("created_at")]
    [MaxLength(6)]
    public DateTime CreatedAt { get; set; }

    [MaxLength(6)]
    public DateTime? UpdatedAt { get; set; }

    public int Status { get; set; }
}
