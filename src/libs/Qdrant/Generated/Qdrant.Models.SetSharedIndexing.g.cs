
#nullable enable

namespace Qdrant
{
    /// <summary>
    /// Body of `PUT /cluster/settings/shared_indexing`. Only the switch: the indexing service and its parameters are configured in the settings, and unknown fields are rejected rather than silently ignored.
    /// </summary>
    public sealed partial class SetSharedIndexing
    {
        /// <summary>
        /// Let new index builds go to the shared indexing service, or keep them local. Builds already running on the service are not affected.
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
        /// Initializes a new instance of the <see cref="SetSharedIndexing" /> class.
        /// </summary>
        /// <param name="enabled">
        /// Let new index builds go to the shared indexing service, or keep them local. Builds already running on the service are not affected.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SetSharedIndexing(
            bool enabled)
        {
            this.Enabled = enabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SetSharedIndexing" /> class.
        /// </summary>
        public SetSharedIndexing()
        {
        }

    }
}