using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using SmartStamp.Constants;

namespace Cosmos_Stamp.Pages.Customer
{
    public class HistoryModel : PageModel
    {
        public List<PaymentItem> Payments { get; set; } = new List<PaymentItem>();

        public IActionResult OnGet()
        {
            string? email = HttpContext.Session.GetString(SessionKeys.UserEmail);

            if (string.IsNullOrEmpty(email))
                return RedirectToPage("/Customer/Verify");

            string conStr = "Server=localhost\\SQLEXPRESS;Database=Cosmos_Stamp;Trusted_Connection=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                string userQuery = "SELECT UserId FROM Users WHERE Email=@e";

                SqlCommand userCmd = new SqlCommand(userQuery, con);
                userCmd.Parameters.AddWithValue("@e", email);

                object result = userCmd.ExecuteScalar();

                if (result != null)
                {
                    int userId = Convert.ToInt32(result);

                    string query = @"SELECT OrderId, CreatedAt, FinalAmount, PaymentStatus
                                     FROM Orders
                                     WHERE UserId=@id
                                     ORDER BY OrderId DESC";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", userId);

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        Payments.Add(new PaymentItem
                        {
                            OrderId = Convert.ToInt32(dr["OrderId"]),
                            CreatedAt = Convert.ToDateTime(dr["CreatedAt"]),
                            FinalAmount = Convert.ToDecimal(dr["FinalAmount"]),
                            PaymentStatus = dr["PaymentStatus"].ToString() ?? ""
                        });
                    }
                }
            }

            return Page();
        }
    }

    public class PaymentItem
    {
        public int OrderId { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal FinalAmount { get; set; }
        public string PaymentStatus { get; set; } = "";
    }
}