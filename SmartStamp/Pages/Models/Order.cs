public class Order
{
    public int OrderId { get; set; }

    public string? Name { get; set; } = "";

    public int UserId { get; set; }
    public User? User { get; set; }

    public int AddressId { get; set; }
    public Address? Address { get; set; }

    public string? OrderNumber { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal DeliveryCharge { get; set; }

    public decimal FinalAmount { get; set; }

    public string? Status { get; set; }

    public string? PaymentStatus { get; set; }

    public string? PaymentId { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? Image { get; set; }

    public string? Email { get; set; }

    public string? TrackingNumber { get; set; }

    public string? CourierPartner { get; set; }
}