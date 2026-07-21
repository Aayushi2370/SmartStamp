public class User
{
    public int UserId { get; set; }

    public string? PhoneNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }

    public string? Email { get; set; }

    public string? AadhaarNumber { get; set; }

    public bool IsAadhaarVerified { get; set; }

    public string? Name { get; set; }

    public string? Username { get; set; }

    public DateTime? DateOfBirth { get; set; }
}