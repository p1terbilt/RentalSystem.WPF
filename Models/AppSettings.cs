using System;

namespace RentalSystem.WPF.Models
{
    public class AppSettings
    {
        public string ApiBaseUrl { get; set; } = "https://localhost:7001/";
        public string Token { get; set; }
        public string UserRole { get; set; }
        public string UserFullName { get; set; }
        public DateTime TokenExpiry { get; set; }
    }
}