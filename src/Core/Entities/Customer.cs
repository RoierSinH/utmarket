using System.Text.RegularExpressions;

namespace UtMarket.Core.Entities;

/// <summary>
/// Domain entity representing a customer.
/// Uses C# 14 'field' keyword for validation logic.
/// </summary>
public sealed class Customer(int customerId, string fullName, string email)
{
    public int CustomerId { get; init; } = customerId;

    /// <summary>
    /// Validates that FullName is not null or empty.
    /// </summary>
    public string FullName
    {
        get => field;
        set => field = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("Full Name cannot be null or empty.") 
            : value;
    } = fullName;

    /// <summary>
    /// Validates email format and non-empty status.
    /// </summary>
    public string Email
    {
        get => field;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Email cannot be null or empty.");

            if (!Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Invalid email format.");

            field = value;
        }
    } = email;

    public bool IsActive { get; set; } = true;
}
