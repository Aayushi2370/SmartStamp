namespace SmartStamp.DTOs
{
    public class OrderRequest
    {
        public string? Mobile { get; set; }

        public string? CustomerName { get; set; }

        public string? Address { get; set; }

        public int Quantity { get; set; }
    }
}