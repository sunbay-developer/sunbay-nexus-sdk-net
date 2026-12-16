using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Requests
{
    /// <summary>
    /// Expire/close a checkout session (<c>POST /v2/checkout/session/expire</c>).
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-12-01
    /// </remarks>
    public class ExpireCheckoutSessionV2Request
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
        /// Session ID to expire, as returned by the create session response
        /// </summary>
        [JsonPropertyName("sessionId")]
        public string SessionId { get; set; } = string.Empty;

        /// <summary>
        /// Reason for closing the session
        /// </summary>
        [JsonPropertyName("reason")]
        public string? Reason { get; set; }
    }
}
