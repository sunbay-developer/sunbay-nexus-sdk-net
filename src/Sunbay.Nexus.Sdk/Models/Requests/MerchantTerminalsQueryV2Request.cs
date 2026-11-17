using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Requests
{
    /// <summary>
    /// Merchant terminals query v2 request (GET /v2/merchant/terminal/query).
    /// Supports pagination with up to 200 terminals per page.
    /// </summary>
    public class MerchantTerminalsQueryV2Request
    {
        /// <summary>
        /// Application ID
        /// </summary>
        [JsonPropertyName("appId")]
        public string AppId { get; set; } = string.Empty;

        /// <summary>
        /// SUNBAY platform merchant unique identifier.
        /// Format: 11-character alphanumeric string starting with M.
        /// </summary>
        [JsonPropertyName("merchantId")]
        public string MerchantId { get; set; } = string.Empty;

        /// <summary>
        /// Page size. Valid range: 1–200. Defaults to 100.
        /// Returns a parameter error if the value is out of range.
        /// </summary>
        [JsonPropertyName("size")]
        public int? Size { get; set; }

        /// <summary>
        /// Pagination token returned by the previous response.
        /// Pass it back to fetch the next page. Omit on the first request.
        /// </summary>
        [JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }
    }
}
