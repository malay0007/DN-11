using System.ComponentModel.DataAnnotations;

namespace DN_11.Models;

public class ServiceRequest
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string StudentName { get; set; } = "";

    [Required, StringLength(20)]
    public string EnrollmentNo { get; set; } = "";

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = "";

    [Required]
    public string Category { get; set; } = "IT Support";

    [Required, StringLength(100)]
    public string Subject { get; set; } = "";

    [Required, StringLength(700, MinimumLength = 10)]
    public string Description { get; set; } = "";

    public string Priority { get; set; } = "Medium";
    public string Status { get; set; } = "Submitted";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? AdminRemark { get; set; }
}

public class UpdateRequest
{
    [Required] public string Status { get; set; } = "Submitted";
    public string Priority { get; set; } = "Medium";
    [StringLength(300)] public string? AdminRemark { get; set; }
}
