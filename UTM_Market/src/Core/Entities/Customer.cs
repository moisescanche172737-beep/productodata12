using System;

namespace UTM_Market.Core.Entities
{
    /// <summary>
    /// Represents a customer in the market.
    /// </summary>
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
