
#nullable enable

namespace Qdrant
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ShardGeneration
    {
        /// <summary>
        /// Random id of the generation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// Version the generation starts at. It covers the versions above it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long Start { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ShardGeneration" /> class.
        /// </summary>
        /// <param name="id">
        /// Random id of the generation
        /// </param>
        /// <param name="start">
        /// Version the generation starts at. It covers the versions above it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ShardGeneration(
            global::System.Guid id,
            long start)
        {
            this.Id = id;
            this.Start = start;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ShardGeneration" /> class.
        /// </summary>
        public ShardGeneration()
        {
        }

    }
}