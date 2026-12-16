using System;
using System.Threading;
using System.Threading.Tasks;
using Sunbay.Nexus.Sdk.Models.Requests;
using Sunbay.Nexus.Sdk.Models.Responses;

namespace Sunbay.Nexus.Sdk
{
    /// <summary>
    /// Contract for the Sunbay Nexus API client. Implementations are thread-safe and
    /// can be shared across concurrent callers. Register via DI or mock in tests.
    /// </summary>
    public interface INexusClient : IAsyncDisposable
    {
        /// <summary>Execute a sale transaction.</summary>
        Task<SaleResponse> SaleAsync(SaleRequest request, CancellationToken cancellationToken = default);

        /// <summary>Authorization (pre-auth).</summary>
        Task<AuthResponse> AuthAsync(AuthRequest request, CancellationToken cancellationToken = default);

        /// <summary>Forced authorization.</summary>
        Task<ForcedAuthResponse> ForcedAuthAsync(ForcedAuthRequest request, CancellationToken cancellationToken = default);

        /// <summary>Incremental authorization.</summary>
        Task<IncrementalAuthResponse> IncrementalAuthAsync(IncrementalAuthRequest request, CancellationToken cancellationToken = default);

        /// <summary>Post authorization (capture).</summary>
        Task<PostAuthResponse> PostAuthAsync(PostAuthRequest request, CancellationToken cancellationToken = default);

        /// <summary>Refund a transaction.</summary>
        Task<RefundResponse> RefundAsync(RefundRequest request, CancellationToken cancellationToken = default);

        /// <summary>Void a transaction.</summary>
        Task<VoidResponse> VoidAsync(VoidRequest request, CancellationToken cancellationToken = default);

        /// <summary>Abort an in-flight terminal transaction.</summary>
        Task<AbortResponse> AbortAsync(AbortRequest request, CancellationToken cancellationToken = default);

        /// <summary>Adjust the tip on a completed transaction.</summary>
        Task<TipAdjustResponse> TipAdjustAsync(TipAdjustRequest request, CancellationToken cancellationToken = default);

        /// <summary>Query a transaction by its identifiers.</summary>
        Task<QueryResponse> QueryAsync(QueryRequest request, CancellationToken cancellationToken = default);

        /// <summary>Query a paginated list of transactions by time range or batch number.</summary>
        Task<TransactionListQueryResponse> TransactionListQueryAsync(TransactionListQueryRequest request, CancellationToken cancellationToken = default);

        /// <summary>Trigger a batch close (settlement).</summary>
        Task<BatchCloseResponse> BatchCloseAsync(BatchCloseRequest request, CancellationToken cancellationToken = default);

        /// <summary>Query current-batch aggregated statistics.</summary>
        Task<BatchQueryResponse> BatchQueryAsync(BatchQueryRequest request, CancellationToken cancellationToken = default);

        /// <summary>Query closed (settled) batch records.</summary>
        Task<BatchCloseListResponse> BatchCloseListAsync(BatchCloseListRequest request, CancellationToken cancellationToken = default);

        /// <summary>Query merchant information.</summary>
        Task<MerchantQueryResponse> MerchantQueryAsync(MerchantQueryRequest request, CancellationToken cancellationToken = default);

        /// <summary>Query terminals bound to a merchant (token-based pagination).</summary>
        /// <remarks>Deprecated. Use <see cref="MerchantTerminalsQueryV2Async"/> instead.</remarks>
        [Obsolete("MerchantTerminalsQueryAsync (v1) is deprecated. Use MerchantTerminalsQueryV2Async instead.")]
        Task<MerchantTerminalsQueryResponse> MerchantTerminalsQueryAsync(MerchantTerminalsQueryRequest request, CancellationToken cancellationToken = default);

        /// <summary>Query terminals bound to a merchant using the v2 interface (token-based pagination, up to 200 per page).</summary>
        Task<MerchantTerminalsQueryV2Response> MerchantTerminalsQueryV2Async(MerchantTerminalsQueryV2Request request, CancellationToken cancellationToken = default);

        /// <summary>Create Hosted Payment Page checkout session.</summary>
        Task<CreateCheckoutSessionResponse> CreateCheckoutSessionAsync(CreateCheckoutSessionRequest request, CancellationToken cancellationToken = default);

        /// <summary>Expire/close a checkout session.</summary>
        Task<ExpireCheckoutSessionResponse> ExpireCheckoutSessionAsync(ExpireCheckoutSessionRequest request, CancellationToken cancellationToken = default);

        /// <summary>Online direct payment without creating an HPP session first.</summary>
        Task<DirectPaymentResponse> DirectPaymentAsync(DirectPaymentRequest request, CancellationToken cancellationToken = default);

        /// <summary>Online refund for checkout transactions.</summary>
        Task<OnlineRefundResponse> OnlineRefundAsync(OnlineRefundRequest request, CancellationToken cancellationToken = default);

        /// <summary>Create checkout session (v2).</summary>
        Task<CreateCheckoutSessionV2Response> CreateCheckoutSessionV2Async(CreateCheckoutSessionV2Request request, CancellationToken cancellationToken = default);

        /// <summary>Query checkout session (v2).</summary>
        Task<QueryCheckoutSessionV2Response> QueryCheckoutSessionV2Async(QueryCheckoutSessionV2Request request, CancellationToken cancellationToken = default);

        /// <summary>Expire/close a checkout session (v2).</summary>
        Task<ExpireCheckoutSessionV2Response> ExpireCheckoutSessionV2Async(ExpireCheckoutSessionV2Request request, CancellationToken cancellationToken = default);

        /// <summary>Online refund for checkout transactions (v2).</summary>
        Task<OnlineRefundV2Response> OnlineRefundV2Async(OnlineRefundV2Request request, CancellationToken cancellationToken = default);
    }
}
