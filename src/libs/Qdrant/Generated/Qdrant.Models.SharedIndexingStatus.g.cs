
#nullable enable

namespace Qdrant
{
    /// <summary>
    /// Response of `GET /cluster/settings/shared_indexing`.
    /// </summary>
    public sealed partial class SharedIndexingStatus
    {
        /// <summary>
        /// Whether a shared indexing service is configured and usable on the peer serving the request. If not, the switch has no effect there.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("configured")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Configured { get; set; }

        /// <summary>
        /// Whether new index builds on the peer serving the request go to the shared indexing service: the switch set through the API, or `indexing_service.enabled_by_default` until it is set. Always `false` if the service is not configured on this peer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SharedIndexingStatus" /> class.
        /// </summary>
        /// <param name="configured">
        /// Whether a shared indexing service is configured and usable on the peer serving the request. If not, the switch has no effect there.
        /// </param>
        /// <param name="enabled">
        /// Whether new index builds on the peer serving the request go to the shared indexing service: the switch set through the API, or `indexing_service.enabled_by_default` until it is set. Always `false` if the service is not configured on this peer.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SharedIndexingStatus(
            bool configured,
            bool enabled)
        {
            this.Configured = configured;
            this.Enabled = enabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SharedIndexingStatus" /> class.
        /// </summary>
        public SharedIndexingStatus()
        {
        }

    }
}