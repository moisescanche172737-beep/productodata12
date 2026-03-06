using System; // Only if needed

namespace UTM_Market.Infrastructure.Models.Data
{
    /// <summary>
    /// Represents the Customer data entity for the persistence layer, mirroring the Clientes table.
    /// Designed for Native AOT compatibility as a simple POCO.
    /// </summary>
    public partial class CustomerEntity
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
