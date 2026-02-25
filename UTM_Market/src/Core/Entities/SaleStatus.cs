namespace UTM_Market.Core.Entities;

/// <summary>
/// Represents the status of a sale transaction.
/// </summary>
public enum SaleStatus
{
    /// <summary>
    /// The sale is currently being processed or is pending completion.
    /// </summary>
    Pending,

    /// <summary>
    /// The sale has been successfully completed and paid.
    /// </summary>
    Completed,

    /// <summary>
    /// The sale has been cancelled.
    /// </summary>
    Cancelled
}
