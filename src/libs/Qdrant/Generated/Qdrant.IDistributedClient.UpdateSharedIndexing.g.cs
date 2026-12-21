#nullable enable

namespace Qdrant
{
    public partial interface IDistributedClient
    {
        /// <summary>
        /// Enable or disable shared indexing<br/>
        /// Let new index builds go to the shared indexing service, or keep them local, on every peer of the cluster.<br/>
        /// The switch is propagated through consensus and persisted, so it survives restarts.<br/>
        /// Only the switch can be changed: the indexing service and its parameters come from the configuration,<br/>
        /// and the request fails if it is not configured on the peer serving it.<br/>
        /// Index builds already running on the shared indexing service are not affected.
        /// </summary>
        /// <param name="wait">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qdrant.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qdrant.UpdateSharedIndexingResponse> UpdateSharedIndexingAsync(

            global::Qdrant.SetSharedIndexing request,
            bool? wait = default,
            global::Qdrant.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Enable or disable shared indexing<br/>
        /// Let new index builds go to the shared indexing service, or keep them local, on every peer of the cluster.<br/>
        /// The switch is propagated through consensus and persisted, so it survives restarts.<br/>
        /// Only the switch can be changed: the indexing service and its parameters come from the configuration,<br/>
        /// and the request fails if it is not configured on the peer serving it.<br/>
        /// Index builds already running on the shared indexing service are not affected.
        /// </summary>
        /// <param name="wait">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qdrant.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qdrant.AutoSDKHttpResponse<global::Qdrant.UpdateSharedIndexingResponse>> UpdateSharedIndexingAsResponseAsync(

            global::Qdrant.SetSharedIndexing request,
            bool? wait = default,
            global::Qdrant.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Enable or disable shared indexing<br/>
        /// Let new index builds go to the shared indexing service, or keep them local, on every peer of the cluster.<br/>
        /// The switch is propagated through consensus and persisted, so it survives restarts.<br/>
        /// Only the switch can be changed: the indexing service and its parameters come from the configuration,<br/>
        /// and the request fails if it is not configured on the peer serving it.<br/>
        /// Index builds already running on the shared indexing service are not affected.
        /// </summary>
        /// <param name="wait">
        /// Default Value: false
        /// </param>
        /// <param name="enabled">
        /// Let new index builds go to the shared indexing service, or keep them local. Builds already running on the service are not affected.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qdrant.UpdateSharedIndexingResponse> UpdateSharedIndexingAsync(
            bool enabled,
            bool? wait = default,
            global::Qdrant.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}