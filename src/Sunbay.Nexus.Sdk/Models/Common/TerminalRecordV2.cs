using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Sunbay.Nexus.Sdk.Models.Common
{
    /// <summary>
    /// Terminal record returned by the v2 merchant terminals query (GET /v2/merchant/terminal/query).
    /// Unlike <see cref="TerminalItem"/> (v1), the serial number field is <c>terminalSn</c> instead of <c>sn</c>.
    /// </summary>
    /// <remarks>
    /// @author andy.li, kiro
    /// @since 2026-11-17
    /// </remarks>
    public class TerminalRecordV2
    {
        /// <summary>
        /// Terminal ID
        /// </summary>
        [JsonPropertyName("terminalId")]
        public string? TerminalId { get; set; }

        /// <summary>
        /// Terminal serial number
        /// </summary>
        [JsonPropertyName("terminalSn")]
        public string? TerminalSn { get; set; }

        /// <summary>
        /// Device vendor / manufacturer
        /// </summary>
        [JsonPropertyName("vendor")]
        public string? Vendor { get; set; }

        /// <summary>
        /// Device model
        /// </summary>
        [JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// Time the terminal was bound to the merchant (ISO 8601)
        /// </summary>
        [JsonPropertyName("createTime")]
        public string? CreateTime { get; set; }

        /// <summary>
        /// TIDs assigned to this terminal by each payment channel (Processor).
        /// A terminal may be onboarded to multiple processors, and each processor assigns its own TID.
        /// </summary>
        [JsonPropertyName("tidList")]
        public List<TerminalTidItem>? TidList { get; set; }
    }
}
