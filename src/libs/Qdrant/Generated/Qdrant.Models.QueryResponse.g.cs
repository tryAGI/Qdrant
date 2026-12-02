
#nullable enable

namespace Qdrant
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("points")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Qdrant.ScoredPoint> Points { get; set; }

        /// <summary>
        /// Error of this query, if it failed. Only set in batch responses requested with `on_error: fail_query`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public global::Qdrant.QueryBatchError? Error { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryResponse" /> class.
        /// </summary>
        /// <param name="points"></param>
        /// <param name="error">
        /// Error of this query, if it failed. Only set in batch responses requested with `on_error: fail_query`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryResponse(
            global::System.Collections.Generic.IList<global::Qdrant.ScoredPoint> points,
            global::Qdrant.QueryBatchError? error)
        {
            this.Points = points ?? throw new global::System.ArgumentNullException(nameof(points));
            this.Error = error;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryResponse" /> class.
        /// </summary>
        public QueryResponse()
        {
        }

    }
}