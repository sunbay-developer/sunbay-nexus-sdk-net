using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Common
{
    /// <summary>
    /// Statistics grouped by channel code and price currency
    /// </summary>
    public class BatchQueryItem
    {
        /// <summary>
        /// Batch number
        /// </summary>
        [JsonPropertyName("batchNo")]
        public string? BatchNo { get; set; }

        /// <summary>
        /// Batch start time, format: yyyy-MM-DDTHH:mm:ss+TIMEZONE (ISO 8601)
        /// </summary>
        [JsonPropertyName("startTime")]
        public string? StartTime { get; set; }

        /// <summary>
        /// Channel code
        /// </summary>
        [JsonPropertyName("channelCode")]
        public string? ChannelCode { get; set; }

        /// <summary>
        /// Price currency (ISO 4217)
        /// </summary>
        [JsonPropertyName("priceCurrency")]
        public string? PriceCurrency { get; set; }

        /// <summary>
        /// Total number of transactions
        /// </summary>
        [JsonPropertyName("totalCount")]
        public int? TotalCount { get; set; }

        /// <summary>
        /// Net amount, using smallest currency unit (minor units)
        /// </summary>
        [JsonPropertyName("netAmount")]
        public long? NetAmount { get; set; }

        /// <summary>
        /// Tip amount, using smallest currency unit (minor units)
        /// </summary>
        [JsonPropertyName("tipAmount")]
        public long? TipAmount { get; set; }

        /// <summary>
        /// Surcharge amount, using smallest currency unit (minor units)
        /// </summary>
        [JsonPropertyName("surchargeAmount")]
        public long? SurchargeAmount { get; set; }

        /// <summary>
        /// Tax amount, using smallest currency unit (minor units)
        /// </summary>
        [JsonPropertyName("taxAmount")]
        public long? TaxAmount { get; set; }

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
