using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Common
{
    /// <summary>
    /// Amount in the v2 query checkout session response (<c>POST /v2/checkout/session/query</c>), used for the session and for its transaction.
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-12-01
    /// </remarks>
    public class CheckoutSessionQueryAmountV2
    {
        /// <summary>
        /// Price currency, ISO 4217.
        /// </summary>
        [JsonPropertyName("priceCurrency")]
        public string? PriceCurrency { get; set; }

        /// <summary>
        /// Total transaction amount in smallest currency unit.
        /// </summary>
        [JsonPropertyName("transAmount")]
        public long? TransAmount { get; set; }
    }
}
