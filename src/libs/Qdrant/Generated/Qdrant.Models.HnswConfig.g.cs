
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Qdrant
{
    /// <summary>
    /// Config of HNSW index
    /// </summary>
    public sealed partial class HnswConfig
    {
        /// <summary>
        /// Number of edges per node in the index graph. Larger the value - more accurate the search, more space required. Set to 0 to disable the main HNSW graph. Additional payload-aware links may still be built when the effective payload M is positive (see payload_m). This setting alone does not guarantee exact search.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("m")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long M { get; set; }

        /// <summary>
        /// Number of neighbours to consider during the index building. Larger the value - more accurate the search, more time required to build index. If unset, derived from `indexing_effort`: 64 for `low`, 100 for `medium`, 200 for `high`, 400 for `xhigh`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ef_construct")]
        public long? EfConstruct { get; set; }

        /// <summary>
        /// Minimal size threshold (in KiloBytes) below which full-scan is preferred over HNSW search. This measures the total size of vectors being queried against. When the maximum estimated amount of points that a condition satisfies is smaller than `full_scan_threshold_kb`, the query planner will use full-scan search instead of HNSW index traversal for better performance. Note: 1Kb = 1 vector of size 256
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("full_scan_threshold")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long FullScanThreshold { get; set; }

        /// <summary>
        /// Number of parallel threads used for background index building. If 0 - automatically select from 8 to 16. Best to keep between 8 and 16 to prevent likelihood of slow building or broken/inefficient HNSW graphs. On small CPUs, less threads are used.<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_indexing_threads")]
        public long? MaxIndexingThreads { get; set; }

        /// <summary>
        /// Deprecated: use `memory` instead. Store HNSW index on disk. If set to false, index will be stored in RAM. Default: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("on_disk")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? OnDisk { get; set; }

        /// <summary>
        /// Memory placement of the HNSW graph. Overrides the deprecated `on_disk` flag if both are set. Default: `cached` (`cold` if `on_disk` is set to true).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memory")]
        public global::Qdrant.Memory? Memory { get; set; }

        /// <summary>
        /// Number of additional payload-aware links per node. If unset, the value of m is used. An effective value of 0 disables these additional links. A positive value allows them for indexed payload fields with HNSW enabled, even when m is 0.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("payload_m")]
        public long? PayloadM { get; set; }

        /// <summary>
        /// Store copies of original and quantized vectors within the HNSW index file. Default: false. Enabling this option will trade the search speed for disk usage by reducing amount of random seeks during the search. Requires quantized vectors to be enabled. Multi-vectors are not supported.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inline_storage")]
        public bool? InlineStorage { get; set; }

        /// <summary>
        /// Algorithm that builds the graph. Default: `auto`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("indexing_algorithm")]
        public global::Qdrant.IndexingAlgorithm? IndexingAlgorithm { get; set; }

        /// <summary>
        /// How much work the graph build may spend on quality. Sets the parameters of graphs built by PiPNN, and the default `ef_construct` of graphs built by HNSW. Default: `medium`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("indexing_effort")]
        public global::Qdrant.IndexingEffort? IndexingEffort { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="HnswConfig" /> class.
        /// </summary>
        /// <param name="m">
        /// Number of edges per node in the index graph. Larger the value - more accurate the search, more space required. Set to 0 to disable the main HNSW graph. Additional payload-aware links may still be built when the effective payload M is positive (see payload_m). This setting alone does not guarantee exact search.
        /// </param>
        /// <param name="fullScanThreshold">
        /// Minimal size threshold (in KiloBytes) below which full-scan is preferred over HNSW search. This measures the total size of vectors being queried against. When the maximum estimated amount of points that a condition satisfies is smaller than `full_scan_threshold_kb`, the query planner will use full-scan search instead of HNSW index traversal for better performance. Note: 1Kb = 1 vector of size 256
        /// </param>
        /// <param name="efConstruct">
        /// Number of neighbours to consider during the index building. Larger the value - more accurate the search, more time required to build index. If unset, derived from `indexing_effort`: 64 for `low`, 100 for `medium`, 200 for `high`, 400 for `xhigh`.
        /// </param>
        /// <param name="maxIndexingThreads">
        /// Number of parallel threads used for background index building. If 0 - automatically select from 8 to 16. Best to keep between 8 and 16 to prevent likelihood of slow building or broken/inefficient HNSW graphs. On small CPUs, less threads are used.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="memory">
        /// Memory placement of the HNSW graph. Overrides the deprecated `on_disk` flag if both are set. Default: `cached` (`cold` if `on_disk` is set to true).
        /// </param>
        /// <param name="payloadM">
        /// Number of additional payload-aware links per node. If unset, the value of m is used. An effective value of 0 disables these additional links. A positive value allows them for indexed payload fields with HNSW enabled, even when m is 0.
        /// </param>
        /// <param name="inlineStorage">
        /// Store copies of original and quantized vectors within the HNSW index file. Default: false. Enabling this option will trade the search speed for disk usage by reducing amount of random seeks during the search. Requires quantized vectors to be enabled. Multi-vectors are not supported.
        /// </param>
        /// <param name="indexingAlgorithm">
        /// Algorithm that builds the graph. Default: `auto`.
        /// </param>
        /// <param name="indexingEffort">
        /// How much work the graph build may spend on quality. Sets the parameters of graphs built by PiPNN, and the default `ef_construct` of graphs built by HNSW. Default: `medium`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public HnswConfig(
            long m,
            long fullScanThreshold,
            long? efConstruct,
            long? maxIndexingThreads,
            global::Qdrant.Memory? memory,
            long? payloadM,
            bool? inlineStorage,
            global::Qdrant.IndexingAlgorithm? indexingAlgorithm,
            global::Qdrant.IndexingEffort? indexingEffort)
        {
            this.M = m;
            this.EfConstruct = efConstruct;
            this.FullScanThreshold = fullScanThreshold;
            this.MaxIndexingThreads = maxIndexingThreads;
            this.Memory = memory;
            this.PayloadM = payloadM;
            this.InlineStorage = inlineStorage;
            this.IndexingAlgorithm = indexingAlgorithm;
            this.IndexingEffort = indexingEffort;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HnswConfig" /> class.
        /// </summary>
        public HnswConfig()
        {
        }

    }
}