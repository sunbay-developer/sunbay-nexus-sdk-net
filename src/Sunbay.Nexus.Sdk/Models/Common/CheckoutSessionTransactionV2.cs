using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Common
{
    /// <summary>
    /// Transaction attached to a session in the v2 query checkout session response.
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-12-01
    /// </remarks>
    public class CheckoutSessionTransactionV2
    {
        /// <summary>
        /// Transaction amount.
        /// </summary>
        [JsonPropertyName("amount")]
        public CheckoutSessionQueryAmountV2? Amount { get; set; }

        /// <summary>
        /// Transaction completion time.
        /// </summary>
        [JsonPropertyName("completeTime")]
        public string? CompleteTime { get; set; }

        /// <summary>
        /// Masked card number.
        /// </summary>
        [JsonPropertyName("maskedPan")]
        public string? MaskedPan { get; set; }

        /// <summary>
        /// Payment method.
        /// </summary>
        [JsonPropertyName("paymentMethod")]
        public string? PaymentMethod { get; set; }

        /// <summary>
        /// Payment token ID.
        /// </summary>
        [JsonPropertyName("tokenId")]
        public string? TokenId { get; set; }

        /// <summary>
        /// SUNBAY transaction ID.
        /// </summary>
        [JsonPropertyName("transactionId")]
        public string? TransactionId { get; set; }

        /// <summary>
        /// Transaction request ID.
        /// </summary>
        [JsonPropertyName("transactionRequestId")]
        public string? TransactionRequestId { get; set; }
    }
}
