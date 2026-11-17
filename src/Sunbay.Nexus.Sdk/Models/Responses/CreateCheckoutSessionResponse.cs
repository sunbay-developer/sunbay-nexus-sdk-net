using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sunbay.Nexus.Sdk.Models.Common;

namespace Sunbay.Nexus.Sdk.Models.Responses
{
    /// <summary>
    /// Response data for create checkout session (Hosted Payment Page).
    /// </summary>
    public class CreateCheckoutSessionResponse : BaseResponse
    {
        /// <summary>
        /// URL to redirect the customer to the Hosted Payment Page
        /// </summary>
        [JsonPropertyName("checkoutUrl")]
        public string? CheckoutUrl { get; set; }

        /// <summary>
        /// Session expiry time (e.g. ISO 8601). Session lifetime is typically 30 minutes from a successful response.
        /// </summary>
        [JsonPropertyName("expiresAt")]
        public string? ExpiresAt { get; set; }

        /// <summary>
        /// Transaction request ID echoed from the request (if returned by API)
        /// </summary>
        [JsonPropertyName("transactionRequestId")]
        public string? TransactionRequestId { get; set; }

        /// <summary>
        /// Checkout or session identifier (if returned by API)
        /// </summary>
        [JsonPropertyName("sessionId")]
        public string? SessionId { get; set; }

        /// <summary>
        /// Application ID
        /// </summary>
        [JsonPropertyName("appId")]
        public string? AppId { get; set; }

        /// <summary>
        /// Merchant ID
        /// </summary>
        [JsonPropertyName("merchantId")]
        public string? MerchantId { get; set; }

        /// <summary>
        /// SUNBAY transaction ID
        /// </summary>
        [JsonPropertyName("transactionId")]
        public string? TransactionId { get; set; }

        /// <summary>
        /// Merchant reference order ID echoed from the request
        /// </summary>
        [JsonPropertyName("referenceOrderId")]
        public string? ReferenceOrderId { get; set; }

        /// <summary>
        /// Amount breakdown
        /// </summary>
        [JsonPropertyName("amount")]
        public CheckoutSessionAmount? Amount { get; set; }

        /// <summary>
        /// Order description
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Cart line items
        /// </summary>
        [JsonPropertyName("productList")]
        public List<CheckoutProductItem>? ProductList { get; set; }

        /// <summary>
        /// Whether billing address is collected on checkout
        /// </summary>
        [JsonPropertyName("collectBillingAddress")]
        public bool? CollectBillingAddress { get; set; }

        /// <summary>
        /// Whether shipping address is collected on checkout
        /// </summary>
        [JsonPropertyName("collectShippingAddress")]
        public bool? CollectShippingAddress { get; set; }

        /// <summary>
        /// Return URL after payment completes or is cancelled
        /// </summary>
        [JsonPropertyName("merchantReturnUrl")]
        public string? MerchantReturnUrl { get; set; }

        /// <summary>
        /// Async webhook URL
        /// </summary>
        [JsonPropertyName("notifyUrl")]
        public string? NotifyUrl { get; set; }
    }
}
