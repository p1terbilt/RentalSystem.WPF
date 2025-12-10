using System;
using System.Collections.Generic;

namespace RentalSystem.WPF.Models
{
    // ===== ВАШИ СУЩЕСТВУЮЩИЕ МОДЕЛИ =====
    public class ClientDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string DocumentNumber { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class InventoryItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string CategoryName { get; set; }
        public string SerialNumber { get; set; }
        public string Status { get; set; }
        public decimal Price { get; set; }
        public decimal DailyRate { get; set; }
        public int Quantity { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class RentalDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal Deposit { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }

        // Поля из API моделей
        public string UserName { get; set; }
        public int InventoryItemId { get; set; }
        public string InventoryItemName { get; set; }
        public DateTime RentalDate { get; set; }
        public DateTime ExpectedReturnDate { get; set; }
        public decimal? TotalCost { get; set; }

        public int RentalDays => (int)(EndDate - StartDate).TotalDays + 1;
        public bool IsOverdue => Status == "Активный" && EndDate < DateTime.Now.Date;
    }

    // ===== ДОПОЛНИТЕЛЬНЫЕ МОДЕЛИ ДЛЯ API =====
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }

    public class LoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class LoginResponseDto
    {
        public string Token { get; set; }
        public DateTime Expires { get; set; }
        public string Role { get; set; }
        public string FullName { get; set; }
        public int UserId { get; set; }
    }

    public class RegisterDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

    public class ChangePasswordDto
    {
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public class UserProfileDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class CreateCategoryDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class CreateClientDto
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string DocumentNumber { get; set; }
    }

    public class CreateInventoryItemDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public int Quantity { get; set; }
        public decimal DailyRate { get; set; }
        public string Status { get; set; }
    }

    public class UpdateInventoryItemDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public int Quantity { get; set; }
        public decimal DailyRate { get; set; }
        public string Status { get; set; }
    }

    public class UpdateQuantityDto
    {
        public int QuantityChange { get; set; }
    }

    public class CreateRentalDto
    {
        public int InventoryItemId { get; set; }
        public int ClientId { get; set; }
        public DateTime ExpectedReturnDate { get; set; }
        public string Notes { get; set; }
    }

    public class ReturnRentalDto
    {
        public DateTime ActualReturnDate { get; set; }
        public string Notes { get; set; }
    }
}