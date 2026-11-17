using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sunbay.Nexus.Sdk.Models.Common;

namespace Sunbay.Nexus.Sdk.Models.Responses
{
    /// <summary>
    /// Merchant terminals query v2 response (GET /v2/merchant/terminal/query).
    /// Note: unlike v1, this response does not echo back the merchantId field.
    /// </summary>
    public class MerchantTerminalsQueryV2Response : BaseResponse
    {
        /// <summary>
        /// Terminal records on the current page
        /// </summary>
        [JsonPropertyName("records")]
        public List<TerminalRecordV2>? Records { get; set; }

        /// <summary>
        /// Pagination token for the next page. Absent or null when this is the last page.
        /// </summary>
        [JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }
    }
}
