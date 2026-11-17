using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Common
{
    /// <summary>
    /// Batch close list item information. Represents a single closed (settled) batch record.
    /// </summary>
    public class BatchCloseListItem
    {
        /// <summary>
        /// Batch number
        /// </summary>
        [JsonPropertyName("batchNo")]
        public string? BatchNo { get; set; }

        /// <summary>
        /// Batch status: S - Success
        /// </summary>
        [JsonPropertyName("batchStatus")]
        public string? BatchStatus { get; set; }

        /// <summary>
        /// Batch close time, ISO 8601 format
        /// </summary>
        [JsonPropertyName("batchTime")]
        public string? BatchTime { get; set; }

        /// <summary>
        /// Total number of transactions in the batch
        /// </summary>
        [JsonPropertyName("totalCount")]
        public int? TotalCount { get; set; }

        /// <summary>
        /// Total net amount, using minor units.
        /// The number of decimal places for each currency can refer to the ISO-4217 standard
        /// </summary>
        [JsonPropertyName("netAmount")]
        public long? NetAmount { get; set; }

        /// <summary>
        /// Transaction currency (ISO 4217, e.g. USD, CNY)
        /// </summary>
        [JsonPropertyName("priceCurrency")]
        public string? PriceCurrency { get; set; }

        /// <summary>
        /// Payment channel code
        /// </summary>
        [JsonPropertyName("channelCode")]
        public string? ChannelCode { get; set; }

        /// <summary>
        /// Terminal serial number
        /// </summary>
        [JsonPropertyName("terminalSn")]
        public string? TerminalSn { get; set; }

        /// <summary>
        /// Merchant Identification number (MID) assigned by the payment processor
        /// </summary>
        [JsonPropertyName("mid")]
        public string? Mid { get; set; }

        /// <summary>
        /// Terminal Identification number (TID) assigned by the payment processor
        /// </summary>
        [JsonPropertyName("tid")]
        public string? Tid { get; set; }

        /// <summary>Number of SALE transactions</summary>
        [JsonPropertyName("saleCount")]
        public int? SaleCount { get; set; }

        /// <summary>Total amount of SALE transactions, using smallest currency unit (minor units)</summary>
        [JsonPropertyName("saleAmount")]
        public long? SaleAmount { get; set; }

        /// <summary>Number of FORCED_AUTH transactions</summary>
        [JsonPropertyName("forceAuthCount")]
        public int? ForceAuthCount { get; set; }

        /// <summary>Total amount of FORCED_AUTH transactions, using smallest currency unit (minor units)</summary>
        [JsonPropertyName("forceAuthAmount")]
        public long? ForceAuthAmount { get; set; }

        /// <summary>Number of POST_AUTH transactions</summary>
        [JsonPropertyName("postAuthCount")]
        public int? PostAuthCount { get; set; }

        /// <summary>Total amount of POST_AUTH transactions, using smallest currency unit (minor units)</summary>
        [JsonPropertyName("postAuthAmount")]
        public long? PostAuthAmount { get; set; }

        /// <summary>Number of REFUND transactions</summary>
        [JsonPropertyName("refundCount")]
        public int? RefundCount { get; set; }

        /// <summary>Total amount of REFUND transactions, using smallest currency unit (minor units)</summary>
        [JsonPropertyName("refundAmount")]
        public long? RefundAmount { get; set; }

        /// <summary>Number of VOID transactions</summary>
        [JsonPropertyName("voidCount")]
        public int? VoidCount { get; set; }

        /// <summary>Total amount of VOID transactions, using smallest currency unit (minor units)</summary>
        [JsonPropertyName("voidAmount")]
        public long? VoidAmount { get; set; }
    }
}
