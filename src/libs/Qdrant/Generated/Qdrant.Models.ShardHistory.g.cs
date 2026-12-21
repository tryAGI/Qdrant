
#nullable enable

namespace Qdrant
{
    /// <summary>
    /// Generations of a shard, with the version they were judged against. Both are needed to tell how much history two replicas share.
    /// </summary>
    public sealed partial class ShardHistory
    {
        /// <summary>
        /// Highest segment version of the shard
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long Version { get; set; }

        /// <summary>
        /// Generations of the shard, oldest first, without an empty last generation. Each covers the versions above its start, up to the start of the next one, or up to `version` for the last.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generations")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Qdrant.ShardGeneration> Generations { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ShardHistory" /> class.
        /// </summary>
        /// <param name="version">
        /// Highest segment version of the shard
        /// </param>
        /// <param name="generations">
        /// Generations of the shard, oldest first, without an empty last generation. Each covers the versions above its start, up to the start of the next one, or up to `version` for the last.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ShardHistory(
            long version,
            global::System.Collections.Generic.IList<global::Qdrant.ShardGeneration> generations)
        {
            this.Version = version;
            this.Generations = generations ?? throw new global::System.ArgumentNullException(nameof(generations));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ShardHistory" /> class.
        /// </summary>
        public ShardHistory()
        {
        }

    }
}