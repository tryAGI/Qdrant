
#nullable enable

namespace Qdrant
{
    /// <summary>
    /// Result of a point in a single prefetch of a query
    /// </summary>
    public sealed partial class PrefetchResult
    {
        /// <summary>
        /// Score the point had in this prefetch, before it was rescored by the parent query. `null` if this prefetch does not produce a score (order by, sample, no query).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("score")]
        public float? Score { get; set; }

        /// <summary>
        /// Results of the inner prefetches of this prefetch, in request order. Absent if this prefetch has no inner prefetches. `null` if the point did not come out of that inner prefetch.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prefetch")]
        public global::System.Collections.Generic.IList<global::Qdrant.PrefetchResult?>? Prefetch { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PrefetchResult" /> class.
        /// </summary>
        /// <param name="score">
        /// Score the point had in this prefetch, before it was rescored by the parent query. `null` if this prefetch does not produce a score (order by, sample, no query).
        /// </param>
        /// <param name="prefetch">
        /// Results of the inner prefetches of this prefetch, in request order. Absent if this prefetch has no inner prefetches. `null` if the point did not come out of that inner prefetch.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PrefetchResult(
            float? score,
            global::System.Collections.Generic.IList<global::Qdrant.PrefetchResult?>? prefetch)
        {
            this.Score = score;
            this.Prefetch = prefetch;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PrefetchResult" /> class.
        /// </summary>
        public PrefetchResult()
        {
        }

    }
}