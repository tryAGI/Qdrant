
#nullable enable

namespace Qdrant
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryRequestBatch
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("searches")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Qdrant.QueryRequest> Searches { get; set; }

        /// <summary>
        /// What to do if one of the queries in the batch fails. Default: `fail_batch`
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("on_error")]
        public global::Qdrant.BatchErrorMode? OnError { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryRequestBatch" /> class.
        /// </summary>
        /// <param name="searches"></param>
        /// <param name="onError">
        /// What to do if one of the queries in the batch fails. Default: `fail_batch`
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryRequestBatch(
            global::System.Collections.Generic.IList<global::Qdrant.QueryRequest> searches,
            global::Qdrant.BatchErrorMode? onError)
        {
            this.Searches = searches ?? throw new global::System.ArgumentNullException(nameof(searches));
            this.OnError = onError;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryRequestBatch" /> class.
        /// </summary>
        public QueryRequestBatch()
        {
        }

    }
}