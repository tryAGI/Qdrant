
#nullable enable

namespace Qdrant
{
    /// <summary>
    /// Additional parameters of the search
    /// </summary>
    public sealed partial class SearchParams
    {
        /// <summary>
        /// Params relevant to HNSW index Size of the beam in a beam-search. Larger the value - more accurate the result, more time required for search.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hnsw_ef")]
        public long? HnswEf { get; set; }

        /// <summary>
        /// Search without approximation. If set to true, search may run long but with exact results. Cannot be used together with `max_sparse_dims`.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exact")]
        public bool? Exact { get; set; }

        /// <summary>
        /// Quantization params
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quantization")]
        public global::Qdrant.QuantizationSearchParams? Quantization { get; set; }

        /// <summary>
        /// If enabled, the engine will only perform search among indexed or small segments. Using this option prevents slow searches in case of delayed index, but does not guarantee that all uploaded vectors will be included in search results<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("indexed_only")]
        public bool? IndexedOnly { get; set; }

        /// <summary>
        /// ACORN search params
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("acorn")]
        public global::Qdrant.AcornSearchParams? Acorn { get; set; }

        /// <summary>
        /// Which population IDF statistics are computed over. By default (or with explicit `"global"`) statistics are collection-wide. Only applicable to sparse vectors with the IDF modifier enabled, and to BM25 over a text index.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("idf")]
        public global::Qdrant.IdfParams? Idf { get; set; }

        /// <summary>
        /// Only applicable to sparse vectors. Keep only the provided number of dimensions from the query. Dimensions are selected by largest absolute weight. This parameter enables approximate sparse search (Qdrant's default is exact): use with caution. Cannot be used together with `exact`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_sparse_dims")]
        public long? MaxSparseDims { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchParams" /> class.
        /// </summary>
        /// <param name="hnswEf">
        /// Params relevant to HNSW index Size of the beam in a beam-search. Larger the value - more accurate the result, more time required for search.
        /// </param>
        /// <param name="exact">
        /// Search without approximation. If set to true, search may run long but with exact results. Cannot be used together with `max_sparse_dims`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="quantization">
        /// Quantization params
        /// </param>
        /// <param name="indexedOnly">
        /// If enabled, the engine will only perform search among indexed or small segments. Using this option prevents slow searches in case of delayed index, but does not guarantee that all uploaded vectors will be included in search results<br/>
        /// Default Value: false
        /// </param>
        /// <param name="acorn">
        /// ACORN search params
        /// </param>
        /// <param name="idf">
        /// Which population IDF statistics are computed over. By default (or with explicit `"global"`) statistics are collection-wide. Only applicable to sparse vectors with the IDF modifier enabled, and to BM25 over a text index.
        /// </param>
        /// <param name="maxSparseDims">
        /// Only applicable to sparse vectors. Keep only the provided number of dimensions from the query. Dimensions are selected by largest absolute weight. This parameter enables approximate sparse search (Qdrant's default is exact): use with caution. Cannot be used together with `exact`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SearchParams(
            long? hnswEf,
            bool? exact,
            global::Qdrant.QuantizationSearchParams? quantization,
            bool? indexedOnly,
            global::Qdrant.AcornSearchParams? acorn,
            global::Qdrant.IdfParams? idf,
            long? maxSparseDims)
        {
            this.HnswEf = hnswEf;
            this.Exact = exact;
            this.Quantization = quantization;
            this.IndexedOnly = indexedOnly;
            this.Acorn = acorn;
            this.Idf = idf;
            this.MaxSparseDims = maxSparseDims;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchParams" /> class.
        /// </summary>
        public SearchParams()
        {
        }

    }
}