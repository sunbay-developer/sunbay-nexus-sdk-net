using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sunbay.Nexus.Sdk.Enums;
using Sunbay.Nexus.Sdk.Models.Common;

namespace Sunbay.Nexus.Sdk.Models.Responses
{
    /// <summary>
    /// Transaction list query response (GET /v1/transaction/list)
    /// </summary>
    public class TransactionListQueryResponse : BaseResponse
    {
        /// <summary>
        /// List of transaction records on the current page
        /// </summary>
        [JsonPropertyName("records")]
        public List<TransactionRecord>? Records { get; set; }

        /// <summary>
        /// Pagination token for the next page. Absent or null when this is the last page.
        /// </summary>
        [JsonPropertyName("nextToken")]
        public string? NextToken { get; set; }
    }

    /// <summary>
    /// A single transaction record within the list query result.
    /// The fields are consistent with the Retrieve Transaction (single query) response.
    /// </summary>
    public class TransactionRecord
    {
        /// <summary>
        /// SUNBAY Nexus transaction ID
        /// </summary>
        [JsonPropertyName("transactionId")]
        public string? TransactionId { get; set; }

        /// <summary>
        /// Transaction request ID
        /// </summary>
        [JsonPropertyName("transactionRequestId")]
        public string? TransactionRequestId { get; set; }

        /// <summary>
        /// Merchant business order reference ID. Present only for sale / auth / forced auth and similar types.
        /// </summary>
        [JsonPropertyName("referenceOrderId")]
        public string? ReferenceOrderId { get; set; }

        /// <summary>
        /// Transaction status
        /// </summary>
        [JsonPropertyName("transactionStatus")]
        public string? TransactionStatus { get; set; }

        /// <summary>
        /// Related subsequent transaction status, indicating lifecycle changes to this transaction
        /// (e.g. a sale that was later refunded). Possible values: VOIDED / INCREMENTAL / REFUNDED / CAPTURE / PART_REFUNDED
        /// </summary>
        [JsonPropertyName("relatedTransactionStatus")]
        public string? RelatedTransactionStatus { get; set; }

        /// <summary>
        /// Transaction type
        /// </summary>
        [JsonPropertyName("transactionType")]
        public string? TransactionType { get; set; }

        /// <summary>
        /// Transaction amount details
        /// </summary>
        [JsonPropertyName("amount")]
        public Amount? Amount { get; set; }

        /// <summary>
        /// Transaction creation time (ISO 8601)
        /// </summary>
        [JsonPropertyName("createTime")]
        public string? CreateTime { get; set; }

        /// <summary>
        /// Transaction completion time (ISO 8601). Optional.
        /// </summary>
        [JsonPropertyName("completeTime")]
        public string? CompleteTime { get; set; }

        /// <summary>
        /// Masked card number
        /// </summary>
        [JsonPropertyName("maskedPan")]
        public string? MaskedPan { get; set; }

        /// <summary>
        /// Card network type
        /// </summary>
        [JsonPropertyName("cardNetworkType")]
        public string? CardNetworkType { get; set; }

        /// <summary>
        /// Payment method ID
        /// </summary>
        [JsonPropertyName("paymentMethodId")]
        public string? PaymentMethodId { get; set; }

        /// <summary>
        /// Sub payment method ID
        /// </summary>
        [JsonPropertyName("subPaymentMethodId")]
        public string? SubPaymentMethodId { get; set; }

        /// <summary>
        /// Batch number
        /// </summary>
        [JsonPropertyName("batchNo")]
        public string? BatchNo { get; set; }

        /// <summary>
        /// Transaction batch settlement status.
        /// N – No batch settlement needed; U – Waiting for batch close; C – Batch closed
        /// </summary>
        [JsonPropertyName("transactionBatchStatus")]
        public string? TransactionBatchStatus { get; set; }

        /// <summary>
        /// Voucher number
        /// </summary>
        [JsonPropertyName("voucherNo")]
        public string? VoucherNo { get; set; }

        /// <summary>
        /// System trace audit number (STAN)
        /// </summary>
        [JsonPropertyName("stan")]
        public string? Stan { get; set; }

        /// <summary>
        /// Retrieval reference number (RRN)
        /// </summary>
        [JsonPropertyName("rrn")]
        public string? Rrn { get; set; }

        /// <summary>
        /// Authorization code
        /// </summary>
        [JsonPropertyName("authCode")]
        public string? AuthCode { get; set; }

        /// <summary>
        /// Card entry mode
        /// </summary>
        [JsonPropertyName("entryMode")]
        public string? EntryMode { get; set; }

        /// <summary>
        /// Authentication method
        /// </summary>
        [JsonPropertyName("authenticationMethod")]
        public string? AuthenticationMethod { get; set; }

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
        /// Terminal serial number
        /// </summary>
        [JsonPropertyName("terminalSn")]
        public string? TerminalSn { get; set; }

        /// <summary>
        /// Transaction description
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Pass-through additional data
        /// </summary>
        [JsonPropertyName("attach")]
        public string? Attach { get; set; }
    }
}
