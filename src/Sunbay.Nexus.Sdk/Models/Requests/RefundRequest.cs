using System.Text.Json.Serialization;
using Sunbay.Nexus.Sdk.Enums;
using Sunbay.Nexus.Sdk.Models.Common;

namespace Sunbay.Nexus.Sdk.Models.Requests
{
    /// <summary>
    /// Refund request
    /// </summary>
    public class RefundRequest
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
        /// Original transaction ID to refund. Either originalTransactionId or originalTransactionRequestId is required for refund with reference. Both must be empty for refund without reference. If both are provided, originalTransactionId takes priority
        /// </summary>
        [JsonPropertyName("originalTransactionId")]
        public string? OriginalTransactionId { get; set; }
        
        /// <summary>
        /// Original transaction request ID to refund. Either originalTransactionId or originalTransactionRequestId is required for refund with reference. Both must be empty for refund without reference. If both are provided, originalTransactionId takes priority
        /// </summary>
        [JsonPropertyName("originalTransactionRequestId")]
        public string? OriginalTransactionRequestId { get; set; }
        
        /// <summary>
        /// Reference order ID. Required for refund without reference, used to associate business records in merchant system. Not required for refund with reference, system will automatically associate with original transaction's reference order ID
        /// </summary>
        [JsonPropertyName("referenceOrderId")]
        public string? ReferenceOrderId { get; set; }
        
        /// <summary>
        /// Transaction request ID for this refund transaction. Unique ID to identify this refund request, used as API idempotency control field
        /// </summary>
        [JsonPropertyName("transactionRequestId")]
        public string TransactionRequestId { get; set; } = string.Empty;
        
        /// <summary>
        /// Amount information
        /// </summary>
        [JsonPropertyName("amount")]
        public RefundAmount Amount { get; set; } = new();
        
        /// <summary>
        /// Payment method information. Only available for refund without reference. Optional, recommended to omit for maximum flexibility
        /// </summary>
        [JsonPropertyName("paymentMethod")]
        public PaymentMethodInfo? PaymentMethod { get; set; }

        /// <summary>
        /// Card network type for card acceptance. Only effective when paymentMethod.category is CARD; when not specified, system auto-detects.
        /// </summary>
        [JsonPropertyName("cardNetworkType")]
        public string? CardNetworkType { get; set; }
        
        /// <summary>
        /// Refund reason description. Should be a real description representing the refund reason
        /// </summary>
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
        
        /// <summary>
        /// Terminal serial number. SUNBAY provided financial POS device serial number for reading bank cards and processing PIN security operations.
        /// Only required when pushToTerminal = true; not needed when pushToTerminal = false.
        /// </summary>
        [JsonPropertyName("terminalSn")]
        public string? TerminalSn { get; set; }
        
        /// <summary>
        /// Additional data, returned as-is, recommended to use JSON format
        /// </summary>
        [JsonPropertyName("attach")]
        public string? Attach { get; set; }
        
        /// <summary>
        /// Asynchronous notification URL
        /// </summary>
        [JsonPropertyName("notifyUrl")]
        public string? NotifyUrl { get; set; }

        /// <summary>
        /// Terminal event asynchronous notification URL. Only effective when pushToTerminal=true. When provided, terminal status events (card swipe, signature, printing, etc.) will be received in real time during the transaction.
        /// </summary>
        [JsonPropertyName("terminalEventNotifyUrl")]
        public string? TerminalEventNotifyUrl { get; set; }
        
        /// <summary>
        /// Transaction expiration time, format: yyyy-MM-DDTHH:mm:ss+TIMEZONE (ISO 8601). Transaction will be closed if payment is not completed after this time. Minimum 3 minutes, maximum 1 day, default 1 day if not provided. Only used for refund without reference (requires customer operation on terminal), not needed for refund with reference
        /// </summary>
        [JsonPropertyName("timeExpire")]
        public string? TimeExpire { get; set; }

        /// <summary>
        /// Receipt print option. NONE: do not print; MERCHANT: merchant copy only; CUSTOMER: customer copy only; BOTH: both copies. Default is NONE when not provided.
        /// </summary>
        [JsonPropertyName("printReceipt")]
        public PrintReceiptOption? PrintReceipt { get; set; }

        /// <summary>
        /// Deprecated. Signature entry location for refund without reference only.
        /// Optional values: ON_SCREEN (terminal screen signature), ON_RECEIPT (receipt signature).
        /// Effective only when both originalTransactionId and originalTransactionRequestId are not provided.
        /// </summary>
        [JsonPropertyName("signatureEntryLocation")]
        public string? SignatureEntryLocation { get; set; }

        /// <summary>
        /// Signature configuration for refund without reference only.
        /// Effective only when both originalTransactionId and originalTransactionRequestId are not provided.
        /// </summary>
        [JsonPropertyName("signatureConfig")]
        public SignatureConfig? SignatureConfig { get; set; }

        /// <summary>
        /// Whether to push the transaction to the terminal. Default: true.
        /// </summary>
        [JsonPropertyName("pushToTerminal")]
        public bool? PushToTerminal { get; set; }
    }
}
