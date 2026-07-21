public class Address
{
    public int AddressId { get; set; }

    public int UserId { get; set; }

    public string? FullAddress { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsDefault { get; set; }
}