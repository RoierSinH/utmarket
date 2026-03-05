namespace Core.Entities;

using System;

public class Customer
{
    public Guid CustomerId { get; init; } = Guid.NewGuid();

    public string FullName
    {
        get;
        set => field = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("FullName cannot be null or empty.") 
            : value;
    }

    public string Email
    {
        get;
        set => field = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("Email cannot be null or empty.") 
            : value;
    }

    public bool IsActive { get; set; } = true;
}