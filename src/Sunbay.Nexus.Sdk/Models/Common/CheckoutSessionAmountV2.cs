using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Common
{
    /// <summary>
    /// Amount returned in the v2 create checkout session response (<c>POST /v2/checkout/session/create</c>).
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-12-01
    /// </remarks>
    public class CheckoutSessionAmountV2
    {
        /// <summary>
        /// Order amount in smallest currency unit.
        /// </summary>
        [JsonPropertyName("orderAmount")]
        public long? OrderAmount { get; set; }

        /// <summary>
        /// Price currency, ISO 4217.
        /// </summary>
        [JsonPropertyName("priceCurrency")]
        public string? PriceCurrency { get; set; }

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
