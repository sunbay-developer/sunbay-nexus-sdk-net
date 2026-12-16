using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sunbay.Nexus.Sdk.Models.Common;

namespace Sunbay.Nexus.Sdk.Models.Requests
{
    /// <summary>
    /// Create checkout session (<c>POST /v2/checkout/session/create</c>).
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-12-01
    /// </remarks>
    public class CreateCheckoutSessionV2Request
    {
        /// <summary>
        /// Application ID assigned by SUNBAY
        /// </summary>
        [JsonPropertyName("appId")]
        public string AppId { get; set; } = string.Empty;

        /// <summary>
        /// Merchant ID assigned by SUNBAY
        /// </summary>
        [JsonPropertyName("merchantId")]
        public string MerchantId { get; set; } = string.Empty;

        /// <summary>
        /// Merchant reference order ID
        /// </summary>
        [JsonPropertyName("referenceOrderId")]
        public string ReferenceOrderId { get; set; } = string.Empty;

        /// <summary>
        /// Amount breakdown
        /// </summary>
        [JsonPropertyName("amount")]
        public CheckoutAmountV2 Amount { get; set; } = new();

        /// <summary>
        /// Order description
        /// </summary>
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Where the customer pays: hosted_page (default), element or sdk
        /// </summary>
        [JsonPropertyName("sessionType")]
        public string? SessionType { get; set; }

        /// <summary>
        /// Cart items
        /// </summary>
        [JsonPropertyName("productList")]
        public List<CheckoutProductItemV2>? ProductList { get; set; }

        /// <summary>
        /// Whether to collect the billing address on checkout
        /// </summary>
        [JsonPropertyName("collectBillingAddress")]
        public bool? CollectBillingAddress { get; set; }

        /// <summary>
        /// Whether to collect the shipping address on checkout
        /// </summary>
        [JsonPropertyName("collectShippingAddress")]
        public bool? CollectShippingAddress { get; set; }

        /// <summary>
        /// Whether the customer may save the card
        /// </summary>
        [JsonPropertyName("allowSaveCard")]
        public bool? AllowSaveCard { get; set; }

        /// <summary>
        /// Customer ID
        /// </summary>
        [JsonPropertyName("customerId")]
        public string? CustomerId { get; set; }

        /// <summary>
        /// Merchant return URL after payment completes or is cancelled
        /// </summary>
        [JsonPropertyName("merchantReturnUrl")]
        public string? MerchantReturnUrl { get; set; }

        /// <summary>
        /// Webhook URL for async payment notifications
        /// </summary>
        [JsonPropertyName("notifyUrl")]
        public string? NotifyUrl { get; set; }
    }
}
