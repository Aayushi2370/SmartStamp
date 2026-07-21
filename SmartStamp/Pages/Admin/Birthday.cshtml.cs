using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Cosmos_Stamp.Pages.Admin
{
    public class BirthdayModel : PageModel
    {
        public List<UserItem> Users { get; set; } = new();

        public void OnGet()
        {
            string conStr = "Server=localhost\\SQLEXPRESS;Database=Cosmos_Stamp;Trusted_Connection=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(conStr);
            con.Open();

            string query = @"
            SELECT Name, PhoneNumber 
            FROM Users
            WHERE DAY(DateOfBirth) = DAY(GETDATE())
            AND MONTH(DateOfBirth) = MONTH(GETDATE())";

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Users.Add(new UserItem
                {
                    Name = dr["Name"].ToString(),
                    Phone = dr["PhoneNumber"].ToString()
                });
            }
        }

        public IActionResult OnPost(string phone)
        {
            // yaha SMS API call karna hai
            // Example:
            // SmsService.Send(phone, "Happy Birthday 🎉");

            return RedirectToPage();
        }
    }

    public class UserItem
    {
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
    }
}