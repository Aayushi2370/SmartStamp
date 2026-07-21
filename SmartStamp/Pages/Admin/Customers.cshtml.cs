using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Cosmos_Stamp.Pages.Admin
{
    public class CustomersModel : PageModel
    {
        public List<CustomerItem> Customers { get; set; } = new();

        public void OnGet()
        {
            string conStr = "Server=localhost\\SQLEXPRESS;Database=Cosmos_Stamp;Trusted_Connection=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(conStr);
            con.Open();
        string query = @"
        SELECT 
            U.UserId,
            U.Name,
            U.Username,
            U.Email,                     
            U.PhoneNumber,
            U.DateOfBirth,              
            COUNT(O.OrderId) TotalOrders,
            ISNULL(CONVERT(varchar, MAX(O.CreatedAt), 106), '-') LastDate,
            ISNULL(MAX(O.Status), '-') Status
        FROM Users U
        LEFT JOIN Orders O ON U.UserId = O.UserId
        GROUP BY U.UserId,U.Name,U.Username,U.Email,U.PhoneNumber,U.DateOfBirth
        ORDER BY U.UserId DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
        {
            Customers.Add(new CustomerItem
            {
                UserId = Convert.ToInt32(dr["UserId"]),
                Name = dr["Name"].ToString(),
                Username = dr["Username"].ToString(),
                Email = dr["Email"].ToString(),   
                Phone = dr["PhoneNumber"].ToString(),
                DateOfBirth = dr["DateOfBirth"] == DBNull.Value 
                                ? "-" 
                                : Convert.ToDateTime(dr["DateOfBirth"]).ToString("dd-MMM-yyyy"),  
                TotalOrders = Convert.ToInt32(dr["TotalOrders"]),
                LastDate = dr["LastDate"].ToString(),
                Status = dr["Status"].ToString()
            });
        }
        }
    }

public class CustomerItem
{
    public int UserId { get; set; }
    public string Name { get; set; } = "";
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";        // ✅ NEW
    public string Phone { get; set; } = "";
    public string DateOfBirth { get; set; } = "";  // ✅ NEW
    public int TotalOrders { get; set; }
    public string LastDate { get; set; } = "";
    public string Status { get; set; } = "";
}
}