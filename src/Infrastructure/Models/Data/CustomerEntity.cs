namespace UtMarket.Infrastructure.Models.Data;

/// <summary>
/// Data model for the [dbo].[Cliente] table.
/// </summary>
/// <param name="customerId">Primary Key.</param>
/// <param name="fullName">Customer's full name.</param>
/// <param name="email">Unique email identifier.</param>
public sealed class CustomerEntity(int customerId, string fullName, string email)
{
    public int CustomerID { get; init; } = customerId;
    public string FullName { get; init; } = fullName;
    public string Email { get; init; } = email;
    public bool IsActive { get; set; } = true;
}
