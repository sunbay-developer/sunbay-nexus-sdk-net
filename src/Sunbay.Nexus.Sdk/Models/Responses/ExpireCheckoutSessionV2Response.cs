using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Responses
{
    /// <summary>
    /// Response for expire checkout session (<c>POST /v2/checkout/session/expire</c>).
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-12-01
    /// </remarks>
    public class ExpireCheckoutSessionV2Response : BaseResponse
    {
        /// <summary>
        /// Session ID
        /// </summary>
        [JsonPropertyName("sessionId")]
        public string? SessionId { get; set; }

        /// <summary>
        /// Session status after the call
        /// </summary>
        [JsonPropertyName("sessionStatus")]
        public string? SessionStatus { get; set; }

        /// <summary>
        /// Session expiry time
        /// </summary>
        [JsonPropertyName("timeExpire")]
        public string? TimeExpire { get; set; }

        /// <summary>
        /// SUNBAY transaction ID associated with the session
        /// </summary>
        [JsonPropertyName("transactionId")]
        public string? TransactionId { get; set; }
    }
}
