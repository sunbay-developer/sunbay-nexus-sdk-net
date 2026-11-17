using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Common
{
    /// <summary>
    /// Tip configuration for the post-authorization request.
    /// Unlike <see cref="TipConfig"/> (used by sale), it does not carry allowTipAdjustment.
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-11-17
    /// </remarks>
    public class PostAuthTipConfig
    {
        /// <summary>
        /// Whether to use SUNBAY platform tip configuration. Default: false.
        /// When true, onScreenTip, tipMode, tipWithTax, and suggestions are ignored.
        /// </summary>
        [JsonPropertyName("useHostConfig")]
        public bool? UseHostConfig { get; set; }

        /// <summary>
        /// Whether to enable on-screen tip
        /// </summary>
        [JsonPropertyName("onScreenTip")]
        public bool? OnScreenTip { get; set; }

        /// <summary>
        /// Tip mode: ON_SALE or AFTER_SALE
        /// </summary>
        [JsonPropertyName("tipMode")]
        public string? TipMode { get; set; }

        /// <summary>
        /// Whether tip includes tax
        /// </summary>
        [JsonPropertyName("tipWithTax")]
        public bool? TipWithTax { get; set; }

        /// <summary>
        /// Tip suggestions configuration
        /// </summary>
        [JsonPropertyName("suggestions")]
        public TipSuggestions? Suggestions { get; set; }
    }
}
