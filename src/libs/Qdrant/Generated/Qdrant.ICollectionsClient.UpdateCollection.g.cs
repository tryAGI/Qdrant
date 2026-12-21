#nullable enable

namespace Qdrant
{
    public partial interface ICollectionsClient
    {
        /// <summary>
        /// Update collection parameters<br/>
        /// Update parameters of the existing collection
        /// </summary>
        /// <param name="collectionName"></param>
        /// <param name="timeout"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qdrant.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qdrant.UpdateCollectionResponse> UpdateCollectionAsync(
            string collectionName,

            global::Qdrant.UpdateCollection request,
            int? timeout = default,
            global::Qdrant.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update collection parameters<br/>
        /// Update parameters of the existing collection
        /// </summary>
        /// <param name="collectionName"></param>
        /// <param name="timeout"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qdrant.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qdrant.AutoSDKHttpResponse<global::Qdrant.UpdateCollectionResponse>> UpdateCollectionAsResponseAsync(
            string collectionName,

            global::Qdrant.UpdateCollection request,
            int? timeout = default,
            global::Qdrant.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update collection parameters<br/>
        /// Update parameters of the existing collection
        /// </summary>
        /// <param name="collectionName"></param>
        /// <param name="timeout"></param>
        /// <param name="vectors">
        /// Map of vector data parameters to update for each named vector. To update parameters in a collection having a single unnamed vector, use an empty string as name.
        /// </param>
        /// <param name="optimizersConfig">
        /// Custom params for Optimizers.  If none - it is left unchanged. This operation is blocking, it will only proceed once all current optimizations are complete
        /// </param>
        /// <param name="params">
        /// Collection base params. If none - it is left unchanged.
        /// </param>
        /// <param name="hnswConfig">
        /// HNSW parameters to update for the collection index. If none - it is left unchanged.
        /// </param>
        /// <param name="quantizationConfig">
        /// Quantization parameters to update. If none - it is left unchanged.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sparseVectors">
        /// Map of sparse vector data parameters to update for each sparse vector.
        /// </param>
        /// <param name="strictModeConfig"></param>
        /// <param name="metadata">
        /// Metadata to update for the collection. If provided, this will merge with existing metadata. Individual keys can be removed by setting their value to `null`.
        /// </param>
        /// <param name="rescoringStrategy">
        /// How a search that rescores quantized results splits the rescoring across segments. Takes effect on the next search; nothing is rebuilt. `auto` returns to the strategy recommended by this version. If none - it is left unchanged.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qdrant.UpdateCollectionResponse> UpdateCollectionAsync(
            string collectionName,
            int? timeout = default,
            global::System.Collections.Generic.Dictionary<string, global::Qdrant.VectorParamsDiff>? vectors = default,
            global::Qdrant.OptimizersConfigDiff? optimizersConfig = default,
            global::Qdrant.CollectionParamsDiff? @params = default,
            global::Qdrant.HnswConfigDiff? hnswConfig = default,
            global::Qdrant.QuantizationConfigDiff? quantizationConfig = default,
            global::System.Collections.Generic.Dictionary<string, global::Qdrant.SparseVectorParams>? sparseVectors = default,
            global::Qdrant.StrictModeConfig? strictModeConfig = default,
            global::Qdrant.Payload? metadata = default,
            global::Qdrant.RescoringStrategy? rescoringStrategy = default,
            global::Qdrant.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}