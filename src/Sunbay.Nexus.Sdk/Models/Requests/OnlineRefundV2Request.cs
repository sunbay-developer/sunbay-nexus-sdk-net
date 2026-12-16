using System.Text.Json.Serialization;
using Sunbay.Nexus.Sdk.Models.Common;

namespace Sunbay.Nexus.Sdk.Models.Requests
{
    /// <summary>
    /// Online refund (<c>POST /v2/checkout/payment/refund</c>).
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-12-01
    /// </remarks>
    public class OnlineRefundV2Request
    {
        /// <summary>
        /// Application ID assigned by SUNBAY
        /// </summary>
        [JsonPropertyName("appId")]
        public string AppId { get; set; } = string.Empty;

        /// <summary>
        /// Merchant ID assigned by SUNBAY
        /// </summary>
        [JsonPropertyName("merchantId")]
        public string MerchantId { get; set; } = string.Empty;

        /// <summary>
        /// Transaction request ID of this refund, used for idempotency
        /// </summary>
        [JsonPropertyName("transactionRequestId")]
        public string TransactionRequestId { get; set; } = string.Empty;

        /// <summary>
        /// Original SUNBAY transaction ID to refund
        /// </summary>
        [JsonPropertyName("originalTransactionId")]
        public string OriginalTransactionId { get; set; } = string.Empty;

        /// <summary>
        /// Refund amount
        /// </summary>
        [JsonPropertyName("amount")]
        public CheckoutAmountV2 Amount { get; set; } = new();

        /// <summary>
        /// Refund description
        /// </summary>
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Additional data, returned as-is
        /// </summary>
        [JsonPropertyName("attach")]
        public string? Attach { get; set; }

        /// <summary>
        /// Webhook URL for async notifications
        /// </summary>
        [JsonPropertyName("notifyUrl")]
        public string? NotifyUrl { get; set; }
    }
}
