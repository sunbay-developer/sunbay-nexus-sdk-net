using System.Text.Json.Serialization;
using Sunbay.Nexus.Sdk.Models.Common;

namespace Sunbay.Nexus.Sdk.Models.Responses
{
    /// <summary>
    /// Online refund response (<c>POST /v2/checkout/payment/refund</c>).
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-12-01
    /// </remarks>
    public class OnlineRefundV2Response : BaseResponse
    {
        /// <summary>
        /// SUNBAY transaction ID of this refund
        /// </summary>
        [JsonPropertyName("transactionId")]
        public string? TransactionId { get; set; }

        /// <summary>
        /// Transaction request ID, returned as-is from the request
        /// </summary>
        [JsonPropertyName("transactionRequestId")]
        public string? TransactionRequestId { get; set; }

        /// <summary>
        /// Original transaction ID
        /// </summary>
        [JsonPropertyName("originalTransactionId")]
        public string? OriginalTransactionId { get; set; }

        /// <summary>
        /// Transaction type
        /// </summary>
        [JsonPropertyName("transactionType")]
        public string? TransactionType { get; set; }

        /// <summary>
        /// Transaction status
        /// </summary>
        [JsonPropertyName("transactionStatus")]
        public string? TransactionStatus { get; set; }

        /// <summary>
        /// Transaction result code
        /// </summary>
        [JsonPropertyName("transactionResultCode")]
        public string? TransactionResultCode { get; set; }

        /// <summary>
        /// Transaction result message
        /// </summary>
        [JsonPropertyName("transactionResultMsg")]
        public string? TransactionResultMsg { get; set; }

        /// <summary>
        /// Refund amount
        /// </summary>
        [JsonPropertyName("amount")]
        public CheckoutAmountV2? Amount { get; set; }

        /// <summary>
        /// Refund description
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Refund creation time
        /// </summary>
        [JsonPropertyName("createTime")]
        public string? CreateTime { get; set; }

        /// <summary>
        /// Refund completion time
        /// </summary>
        [JsonPropertyName("completeTime")]
        public string? CompleteTime { get; set; }
    }
}
