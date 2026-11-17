using System.Text.Json.Serialization;
using Sunbay.Nexus.Sdk.Enums;

namespace Sunbay.Nexus.Sdk.Models.Requests
{
    /// <summary>
    /// Batch close request
    /// </summary>
    public class BatchCloseRequest
    {
        /// <summary>
        /// Application ID
        /// </summary>
        [JsonPropertyName("appId")]
        public string AppId { get; set; } = string.Empty;
        
        /// <summary>
        /// Merchant ID
        /// </summary>
        [JsonPropertyName("merchantId")]
        public string MerchantId { get; set; } = string.Empty;
        
        /// <summary>
        /// Channel code. Optional, used to specify a particular channel for batch close.
        /// </summary>
        [JsonPropertyName("channelCode")]
        public string ChannelCode { get; set; } = string.Empty;

        /// <summary>
        /// Batch close request unique identifier. Unique ID to identify this batch close request, used as API idempotency control field, can be used later to query batch close results
        /// </summary>
        [JsonPropertyName("transactionRequestId")]
        public string TransactionRequestId { get; set; } = string.Empty;
        
        /// <summary>
        /// Terminal serial number. SUNBAY provided financial POS device serial number for reading bank cards and processing PIN security operations
        /// </summary>
        [JsonPropertyName("terminalSn")]
        public string TerminalSn { get; set; } = string.Empty;
        
        /// <summary>
        /// Batch close description
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        
        /// <summary>
        /// Additional data, returned as-is, recommended to use JSON format
        /// </summary>
        [JsonPropertyName("attach")]
        public string? Attach { get; set; }

        /// <summary>
        /// Batch close report print option. TOTAL: summary only; DETAIL: detail only; BOTH: summary + detail; NONE: no report; AUTO: use SUNBAY platform configuration.
        /// When omitted, SUNBAY platform configuration is used.
        /// </summary>
        [JsonPropertyName("printReceipt")]
        public BatchClosePrintReceiptOption? PrintReceipt { get; set; }
    }
}
