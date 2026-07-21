using System;

namespace SmartStamp.Models   // ⚠️ IMPORTANT (same project namespace)
{
    public class Notification
    {
        public int Id { get; set; }

        public string UserEmail { get; set; } = "";


        public string Title { get; set; } = "";

        public string Message { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}