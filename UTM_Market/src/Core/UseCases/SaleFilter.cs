using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// A data transfer object representing the criteria for filtering sales.
/// This object is used by the application layer and passed to core use cases.
/// </summary>
public record SaleFilter(DateTime? StartDate, DateTime? EndDate)
{
    public string? Folio { get; init; }
    public SaleStatus? Status { get; init; }
    public decimal? MinimumTotal { get; init; }
}
