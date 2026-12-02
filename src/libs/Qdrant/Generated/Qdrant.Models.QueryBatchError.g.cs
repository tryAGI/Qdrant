
#nullable enable

namespace Qdrant
{
    /// <summary>
    /// Error of a single query in a batch
    /// </summary>
    public sealed partial class QueryBatchError
    {
        /// <summary>
        /// Category of an error of a single query in a batch<br/>
        /// * `point_not_found` - a point referenced by the query (e.g. as a recommend example) does not exist * `not_found` - some other object referenced by the query does not exist * `bad_request` - the query is invalid * `other` - any other error
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qdrant.JsonConverters.QueryBatchErrorCodeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qdrant.QueryBatchErrorCode Code { get; set; }

        /// <summary>
        /// Human-readable description of the error
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// ID of the point which was not found, if `code` is `point_not_found`
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("point_id")]
        public global::Qdrant.ExtendedPointId? PointId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryBatchError" /> class.
        /// </summary>
        /// <param name="code">
        /// Category of an error of a single query in a batch<br/>
        /// * `point_not_found` - a point referenced by the query (e.g. as a recommend example) does not exist * `not_found` - some other object referenced by the query does not exist * `bad_request` - the query is invalid * `other` - any other error
        /// </param>
        /// <param name="message">
        /// Human-readable description of the error
        /// </param>
        /// <param name="pointId">
        /// ID of the point which was not found, if `code` is `point_not_found`
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryBatchError(
            global::Qdrant.QueryBatchErrorCode code,
            string message,
            global::Qdrant.ExtendedPointId? pointId)
        {
            this.Code = code;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.PointId = pointId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryBatchError" /> class.
        /// </summary>
        public QueryBatchError()
        {
        }

    }
}