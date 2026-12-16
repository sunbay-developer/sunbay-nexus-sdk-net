using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Common
{
    /// <summary>
    /// Amount breakdown for the v2 online checkout APIs (session create request, refund request and refund response). All amounts are in the smallest currency unit.
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-12-01
    /// </remarks>
    public class CheckoutAmountV2
    {
        /// <summary>
        /// Order amount (required).
        /// </summary>
        [JsonPropertyName("orderAmount")]
        public long OrderAmount { get; set; }

        /// <summary>
        /// Price currency, ISO 4217 (required).
        /// </summary>
        [JsonPropertyName("priceCurrency")]
        public string PriceCurrency { get; set; } = string.Empty;

        /// <summary>
        /// Tax amount.
        /// </summary>
        [JsonPropertyName("taxAmount")]
        public long? TaxAmount { get; set; }

        /// <summary>
        /// Surcharge amount.
        /// </summary>
        [JsonPropertyName("surchargeAmount")]
        public long? SurchargeAmount { get; set; }

        /// <summary>
        /// Tip amount.
        /// </summary>
        [JsonPropertyName("tipAmount")]
        public long? TipAmount { get; set; }

        /// <summary>
        /// Total transaction amount.
        /// </summary>
        [JsonPropertyName("transAmount")]
        public long? TransAmount { get; set; }
    }
}
