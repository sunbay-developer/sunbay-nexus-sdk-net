using System.Text.Json.Serialization;
using Sunbay.Nexus.Sdk.Models.Common;

namespace Sunbay.Nexus.Sdk.Models.Responses
{
    /// <summary>
    /// Response data for query checkout session (<c>POST /v2/checkout/session/query</c>).
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-12-01
    /// </remarks>
    public class QueryCheckoutSessionV2Response : BaseResponse
    {
        /// <summary>
        /// Session ID
        /// </summary>
        [JsonPropertyName("sessionId")]
        public string? SessionId { get; set; }

        /// <summary>
        /// Session status: ACTIVE / PROCESSING / COMPLETED / EXPIRED / INACTIVE
        /// </summary>
        [JsonPropertyName("sessionStatus")]
        public string? SessionStatus { get; set; }

        /// <summary>
        /// Order status: U / P / S / F / C
        /// </summary>
        [JsonPropertyName("orderStatus")]
        public string? OrderStatus { get; set; }

        /// <summary>
        /// Merchant reference order ID
        /// </summary>
        [JsonPropertyName("referenceOrderId")]
        public string? ReferenceOrderId { get; set; }

        /// <summary>
        /// Session expiry time
        /// </summary>
        [JsonPropertyName("timeExpire")]
        public string? TimeExpire { get; set; }

        /// <summary>
        /// Session amount
        /// </summary>
        [JsonPropertyName("amount")]
        public CheckoutSessionQueryAmountV2? Amount { get; set; }

        /// <summary>
        /// Transaction of the session
        /// </summary>
        [JsonPropertyName("transaction")]
        public CheckoutSessionTransactionV2? Transaction { get; set; }
    }
}
