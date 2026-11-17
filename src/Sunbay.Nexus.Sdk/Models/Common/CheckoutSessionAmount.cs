using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Common
{
    /// <summary>
    /// Amount returned in the create checkout session response (POST /v1/checkout/create-session).
    /// The response only carries these four fields; the request uses <see cref="CheckoutAmount"/>.
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-11-17
    /// </remarks>
    public class CheckoutSessionAmount
    {
        /// <summary>
        /// Order amount in smallest currency unit.
        /// </summary>
        [JsonPropertyName("orderAmount")]
        public long? OrderAmount { get; set; }

        /// <summary>
        /// Price currency (ISO 4217).
        /// </summary>
        [JsonPropertyName("priceCurrency")]
        public string? PriceCurrency { get; set; }

        /// <summary>
        /// Surcharge amount in smallest currency unit.
        /// </summary>
        [JsonPropertyName("surchargeAmount")]
        public long? SurchargeAmount { get; set; }

        /// <summary>
        /// Tax amount in smallest currency unit.
        /// </summary>
        [JsonPropertyName("taxAmount")]
        public long? TaxAmount { get; set; }
    }
}
