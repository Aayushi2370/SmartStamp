using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Cosmos_Stamp.Pages.Admin
{
    public class PaymentsModel : PageModel
    {
        public List<PaymentItem> Payments { get; set; } = new();

        public void OnGet()
        {
            string conStr = "Server=localhost\\SQLEXPRESS;Database=Cosmos_Stamp;Trusted_Connection=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(conStr);
            con.Open();

            string query = @"
            SELECT 
                O.OrderId,
                U.Name,
                U.PhoneNumber,
                O.FinalAmount,
                O.PaymentStatus,
                O.CreatedAt
            FROM Orders O
            JOIN Users U ON O.UserId = U.UserId
            ORDER BY O.OrderId DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Payments.Add(new PaymentItem
                {
                    OrderId = Convert.ToInt32(dr["OrderId"]),
                    Name = dr["Name"].ToString(),
                    Phone = dr["PhoneNumber"].ToString(),
                    Amount = Convert.ToDecimal(dr["FinalAmount"]),
                    PaymentStatus = dr["PaymentStatus"].ToString(),
                    Date = Convert.ToDateTime(dr["CreatedAt"]).ToString("dd-MMM-yyyy")
                });
            }
        }
    }

    public class PaymentItem
    {
        public int OrderId { get; set; }
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; } = "";
        public string Date { get; set; } = "";
    }
}