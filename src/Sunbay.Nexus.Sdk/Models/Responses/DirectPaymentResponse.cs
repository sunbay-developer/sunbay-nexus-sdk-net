using System.Text.Json.Serialization;
using Sunbay.Nexus.Sdk.Models.Common;

namespace Sunbay.Nexus.Sdk.Models.Responses
{
    /// <summary>
    /// Response data for online direct payment (<c>POST /v1/checkout/sale</c>).
    /// </summary>
    public class DirectPaymentResponse : BaseResponse
    {
        /// <summary>
        /// SUNBAY transaction ID (if returned)
        /// </summary>
        [JsonPropertyName("transactionId")]
        public string? TransactionId { get; set; }

        /// <summary>
        /// Reference order ID
        /// </summary>
        [JsonPropertyName("referenceOrderId")]
        public string? ReferenceOrderId { get; set; }

        /// <summary>
        /// Transaction request ID
        /// </summary>
        [JsonPropertyName("transactionRequestId")]
        public string? TransactionRequestId { get; set; }

        /// <summary>
        /// Next step the customer must take (e.g. 3DS redirect); null when none is required
        /// </summary>
        [JsonPropertyName("action")]
        public CheckoutAction? Action { get; set; }

        /// <summary>
        /// Transaction amount breakdown
        /// </summary>
        [JsonPropertyName("amount")]
        public Amount? Amount { get; set; }

        /// <summary>
        /// Authorization code
        /// </summary>
        [JsonPropertyName("authCode")]
        public string? AuthCode { get; set; }

        /// <summary>
        /// Cardholder authentication method
        /// </summary>
        [JsonPropertyName("authenticationMethod")]
        public string? AuthenticationMethod { get; set; }

        /// <summary>
        /// Card network type
        /// </summary>
        [JsonPropertyName("cardNetworkType")]
        public string? CardNetworkType { get; set; }

        /// <summary>
        /// Completion time
        /// </summary>
        [JsonPropertyName("completeTime")]
        public string? CompleteTime { get; set; }

        /// <summary>
        /// Creation time
        /// </summary>
        [JsonPropertyName("createTime")]
        public string? CreateTime { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Card entry mode
        /// </summary>
        [JsonPropertyName("entryMode")]
        public string? EntryMode { get; set; }

        /// <summary>
        /// Masked card number
        /// </summary>
        [JsonPropertyName("maskedPan")]
        public string? MaskedPan { get; set; }

        /// <summary>
        /// Payment method ID
        /// </summary>
        [JsonPropertyName("paymentMethodId")]
        public string? PaymentMethodId { get; set; }

        /// <summary>
        /// Retrieval reference number
        /// </summary>
        [JsonPropertyName("rrn")]
        public string? Rrn { get; set; }

        /// <summary>
        /// System trace audit number
        /// </summary>
        [JsonPropertyName("stan")]
        public string? Stan { get; set; }

        /// <summary>
        /// Sub payment method ID
        /// </summary>
        [JsonPropertyName("subPaymentMethodId")]
        public string? SubPaymentMethodId { get; set; }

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
        /// Transaction status
        /// </summary>
        [JsonPropertyName("transactionStatus")]
        public string? TransactionStatus { get; set; }

        /// <summary>
        /// Transaction type
        /// </summary>
        [JsonPropertyName("transactionType")]
        public string? TransactionType { get; set; }

        /// <summary>
        /// Voucher number
        /// </summary>
        [JsonPropertyName("voucherNo")]
        public string? VoucherNo { get; set; }
    }
}
