using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using SmartStamp.Constants;

namespace Cosmos_Stamp.Pages.Customer
{
    public class OrdersModel : PageModel
    {
        public List<OrderItem> Orders { get; set; } = new List<OrderItem>();
        public IActionResult OnGet()
{
    var email = HttpContext.Session.GetString(SessionKeys.UserEmail);
    // ❌ No session → go verify
    if (string.IsNullOrEmpty(email))
    {
        return RedirectToPage("/Customer/Verify");
    }

    string conStr = "Server=localhost\\SQLEXPRESS;Database=Cosmos_Stamp;Trusted_Connection=True;TrustServerCertificate=True";

    using (SqlConnection con = new SqlConnection(conStr))
    {
        con.Open();

        // 🔍 Check email exists
        string checkQuery = "SELECT COUNT(*) FROM Users WHERE Email=@e";
        SqlCommand checkCmd = new SqlCommand(checkQuery, con);
        checkCmd.Parameters.AddWithValue("@e", email);

        int count = (int)checkCmd.ExecuteScalar();

        // ❌ Email not found → force verify
        if (count == 0)
        {
            HttpContext.Session.Remove("UserEmail");   // clean session
            return RedirectToPage("/Customer/Verify");
        }

        // ✅ Load orders
        string query = @"
        SELECT o.OrderId, o.OrderNumber, o.CreatedAt, o.Status, o.FinalAmount, u.Name 
        FROM Orders o
        JOIN Users u ON o.UserId = u.UserId
        WHERE o.Email = @e
        ORDER BY o.OrderId DESC";

        SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@e", email);

        SqlDataReader dr = cmd.ExecuteReader();

        while (dr.Read())
        {
            Orders.Add(new OrderItem
            {
                OrderId = Convert.ToInt32(dr["OrderId"]),
                OrderNumber = dr["OrderNumber"]?.ToString() ?? "",
                CreatedAt = Convert.ToDateTime(dr["CreatedAt"]),
                Status = dr["Status"]?.ToString() ?? "",
                FinalAmount = Convert.ToDecimal(dr["FinalAmount"]),
                Name = dr["Name"]?.ToString() ?? ""
            });
        }
    }

    return Page();
}

        public class OrderItem
        {
            public int OrderId { get; set; }
            public string OrderNumber { get; set; } = "";
            public DateTime CreatedAt { get; set; }
            public string Status { get; set; } = "";
            public decimal FinalAmount { get; set; }
            public string Name { get; set; } = ""; 
           
        }
    }
}