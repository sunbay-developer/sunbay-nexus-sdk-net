using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Common
{
    /// <summary>
    /// Next step the customer must take for online direct payment (<c>POST /v1/checkout/sale</c>),
    /// e.g. a 3DS redirect. Returned only when an action is required.
    /// </summary>
    public class CheckoutAction
    {
        /// <summary>
        /// Action type: REDIRECT / QR_CODE
        /// </summary>
        [JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// URL to redirect the customer to (for type REDIRECT)
        /// </summary>
        [JsonPropertyName("redirectUrl")]
        public string? RedirectUrl { get; set; }
    }
}
