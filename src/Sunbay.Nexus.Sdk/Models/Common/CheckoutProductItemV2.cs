using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Common
{
    /// <summary>
    /// Product entry in the v2 checkout <c>productList</c>.
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-12-01
    /// </remarks>
    public class CheckoutProductItemV2
    {
        /// <summary>
        /// Product name.
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Quantity.
        /// </summary>
        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        /// <summary>
        /// Unit price in smallest currency unit.
        /// </summary>
        [JsonPropertyName("unitPrice")]
        public long UnitPrice { get; set; }
    }
}
