using System.ComponentModel.DataAnnotations;

namespace UTM_Market.Infrastructure.Data;

/// <summary>
/// Configuration options for the database connection.
/// </summary>
public class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";

    [Required(AllowEmptyStrings = false)]
    public required string DefaultConnection
    {
        get => field;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Database connection string cannot be null or whitespace.", nameof(DefaultConnection));
            }
            field = value;
        }
    }
}
