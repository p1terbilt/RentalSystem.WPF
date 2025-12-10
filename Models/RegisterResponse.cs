using System;

namespace RentalSystem.WPF.Models
{
    public class RegisterResponse
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Message { get; set; }
        public bool Success { get; set; }
    }
}