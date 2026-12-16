using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sunbay.Nexus.Sdk.Models.Common;

namespace Sunbay.Nexus.Sdk.Models.Responses
{
    /// <summary>
    /// Response data for create checkout session (<c>POST /v2/checkout/session/create</c>).
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-12-01
    /// </remarks>
    public class CreateCheckoutSessionV2Response : BaseResponse
    {
        /// <summary>
        /// Session ID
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
        /// Session expiry time
        /// </summary>
        [JsonPropertyName("timeExpire")]
        public string? TimeExpire { get; set; }

        /// <summary>
        /// Hosted payment page URL (sessionType hosted_page)
        /// </summary>
        [JsonPropertyName("checkoutUrl")]
        public string? CheckoutUrl { get; set; }

        /// <summary>
        /// Client secret used to initialize the checkout component (sessionType element or sdk)
        /// </summary>
        [JsonPropertyName("checkoutClientSecret")]
        public string? CheckoutClientSecret { get; set; }

        /// <summary>
        /// Customer access secret
        /// </summary>
        [JsonPropertyName("customerAccessSecret")]
        public string? CustomerAccessSecret { get; set; }

        /// <summary>
        /// Merchant reference order ID
        /// </summary>
        [JsonPropertyName("referenceOrderId")]
        public string? ReferenceOrderId { get; set; }

        /// <summary>
        /// Amount breakdown
        /// </summary>
        [JsonPropertyName("amount")]
        public CheckoutSessionAmountV2? Amount { get; set; }

        /// <summary>
        /// Order description
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Cart items
        /// </summary>
        [JsonPropertyName("productList")]
        public List<CheckoutProductItemV2>? ProductList { get; set; }

        /// <summary>
        /// Whether the billing address is collected on checkout
        /// </summary>
        [JsonPropertyName("collectBillingAddress")]
        public bool? CollectBillingAddress { get; set; }

        /// <summary>
        /// Whether the shipping address is collected on checkout
        /// </summary>
        [JsonPropertyName("collectShippingAddress")]
        public bool? CollectShippingAddress { get; set; }

        /// <summary>
        /// Whether the customer may save the card
        /// </summary>
        [JsonPropertyName("allowSaveCard")]
        public bool? AllowSaveCard { get; set; }

        /// <summary>
        /// Merchant return URL
        /// </summary>
        [JsonPropertyName("merchantReturnUrl")]
        public string? MerchantReturnUrl { get; set; }

        /// <summary>
        /// Webhook URL
        /// </summary>
        [JsonPropertyName("notifyUrl")]
        public string? NotifyUrl { get; set; }
    }
}
