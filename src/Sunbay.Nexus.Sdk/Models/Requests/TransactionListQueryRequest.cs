using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sunbay.Nexus.Sdk.Enums;

namespace Sunbay.Nexus.Sdk.Models.Requests
{
    /// <summary>
    /// Transaction list query request (GET /v1/transaction/list).
    /// Supports two mutually exclusive query modes:
    /// 1. Time range query: provide startTime + endTime (span must not exceed 7 days).
    /// 2. Batch query: provide batchNo.
    /// </summary>
    public class TransactionListQueryRequest
    {
        /// <summary>
        /// Application ID
        /// </summary>
        [JsonPropertyName("appId")]
        public string AppId { get; set; } = string.Empty;

        /// <summary>
        /// SUNBAY platform merchant unique identifier.
        /// Format: 11-character alphanumeric string starting with M.
        /// The result includes both in-store and online transactions for this merchant.
        /// </summary>
        [JsonPropertyName("merchantId")]
        public string MerchantId { get; set; } = string.Empty;

        /// <summary>
        /// Query start time (ISO 8601 with timezone). Used with endTime for time-range queries.
        /// Mutually exclusive with batchNo.
        /// </summary>
        [JsonPropertyName("startTime")]
        public string? StartTime { get; set; }

        /// <summary>
        /// Query end time (ISO 8601 with timezone). Used with startTime for time-range queries.
        /// The span between startTime and endTime must not exceed 7 days.
        /// Mutually exclusive with batchNo.
        /// </summary>
        [JsonPropertyName("endTime")]
        public string? EndTime { get; set; }

        /// <summary>
        /// Batch number to query. Mutually exclusive with startTime / endTime.
        /// </summary>
        [JsonPropertyName("batchNo")]
        public string? BatchNo { get; set; }

        /// <summary>
        /// Filter by transaction status. Optional.
        /// </summary>
        [JsonPropertyName("txnStatus")]
        public string? TxnStatus { get; set; }

        /// <summary>
        /// Filter by transaction types. Supports multiple values. Optional.
        /// </summary>
        [JsonPropertyName("txnTypeArray")]
        public List<string>? TxnTypeArray { get; set; }

        /// <summary>
        /// Filter by terminal serial number. Optional.
        /// </summary>
        [JsonPropertyName("terminalSn")]
        public string? TerminalSn { get; set; }

        /// <summary>
        /// Page size. Valid range: 1–200. Defaults to 100 when not specified.
        /// </summary>
        [JsonPropertyName("size")]
        public int? Size { get; set; }

        /// <summary>
        /// Pagination token returned by the previous response. Omit on the first request.
        /// </summary>
        [JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }
    }
}
