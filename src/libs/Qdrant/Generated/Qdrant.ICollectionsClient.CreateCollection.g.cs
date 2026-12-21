#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Qdrant
{
    public partial interface ICollectionsClient
    {
        /// <summary>
        /// Create collection<br/>
        /// Create new collection with given parameters
        /// </summary>
        /// <param name="collectionName"></param>
        /// <param name="timeout"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qdrant.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qdrant.CreateCollectionResponse> CreateCollectionAsync(
            string collectionName,

            global::Qdrant.CreateCollection request,
            int? timeout = default,
            global::Qdrant.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create collection<br/>
        /// Create new collection with given parameters
        /// </summary>
        /// <param name="collectionName"></param>
        /// <param name="timeout"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qdrant.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qdrant.AutoSDKHttpResponse<global::Qdrant.CreateCollectionResponse>> CreateCollectionAsResponseAsync(
            string collectionName,

            global::Qdrant.CreateCollection request,
            int? timeout = default,
            global::Qdrant.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create collection<br/>
        /// Create new collection with given parameters
        /// </summary>
        /// <param name="collectionName"></param>
        /// <param name="timeout"></param>
        /// <param name="vectors">
        /// Vector params separator for single and multiple vector modes Single mode:<br/>
        /// { "size": 128, "distance": "Cosine" }<br/>
        /// or multiple mode:<br/>
        /// { "default": { "size": 128, "distance": "Cosine" } }
        /// </param>
        /// <param name="shardNumber">
        /// For auto sharding: Number of shards in collection. - If not specified, selected automatically - Minimum is 1<br/>
        /// For custom sharding: Number of shards in collection per shard group. - Default is 1, meaning that each shard key will be mapped to a single shard - Minimum is 1<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="shardingMethod">
        /// Sharding method Default is Auto - points are distributed across all available shards Custom - points are distributed across shards according to shard key<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="replicationFactor">
        /// Number of shards replicas. Default is 1 Minimum is 1<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="writeConsistencyFactor">
        /// Defines how many replicas should apply the operation for us to consider it successful. Increasing this number will make the collection more resilient to inconsistencies, but will also make it fail if not enough replicas are available. Does not have any performance impact.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="payload">
        /// Configuration of the payload storage<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="idTracker">
        /// Configuration of the point id tracker<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="rescoringStrategy">
        /// How a search that rescores quantized results splits the rescoring across segments. Default: `auto`, the strategy recommended by this version (`by_shard`).
        /// </param>
        /// <param name="hnswConfig">
        /// Custom params for HNSW index. If none - values from service configuration file are used.
        /// </param>
        /// <param name="walConfig">
        /// Custom params for WAL. If none - values from service configuration file are used.
        /// </param>
        /// <param name="optimizersConfig">
        /// Custom params for Optimizers.  If none - values from service configuration file are used.
        /// </param>
        /// <param name="quantizationConfig">
        /// Quantization parameters. If none - quantization is disabled.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sparseVectors">
        /// Sparse vector data config.
        /// </param>
        /// <param name="strictModeConfig">
        /// Strict-mode config.
        /// </param>
        /// <param name="metadata">
        /// Arbitrary JSON metadata for the collection This can be used to store application-specific information such as creation time, migration data, inference model info, etc.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qdrant.CreateCollectionResponse> CreateCollectionAsync(
            string collectionName,
            int? timeout = default,
            global::Qdrant.VectorsConfig? vectors = default,
            long? shardNumber = default,
            global::Qdrant.ShardingMethod? shardingMethod = default,
            long? replicationFactor = default,
            long? writeConsistencyFactor = default,
            global::Qdrant.PayloadStorageParams? payload = default,
            global::Qdrant.IdTrackerParams? idTracker = default,
            global::Qdrant.RescoringStrategy? rescoringStrategy = default,
            global::Qdrant.HnswConfigDiff? hnswConfig = default,
            global::Qdrant.WalConfigDiff? walConfig = default,
            global::Qdrant.OptimizersConfigDiff? optimizersConfig = default,
            global::Qdrant.QuantizationConfig? quantizationConfig = default,
            global::System.Collections.Generic.Dictionary<string, global::Qdrant.SparseVectorParams>? sparseVectors = default,
            global::Qdrant.StrictModeConfig? strictModeConfig = default,
            global::Qdrant.Payload? metadata = default,
            global::Qdrant.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}