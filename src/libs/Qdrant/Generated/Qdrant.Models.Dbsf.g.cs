
#nullable enable

namespace Qdrant
{
    /// <summary>
    /// Parameters for Distribution-Based Score Fusion
    /// </summary>
    public sealed partial class Dbsf
    {
        /// <summary>
        /// Weights for each prefetch source. Normalized scores of each prefetch are multiplied by its weight before being summed. Higher weight gives more influence on the final ranking. If not specified, all prefetches are weighted equally. The number of weights should match the number of prefetches. Weights must be non-negative.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("weights")]
        public global::System.Collections.Generic.IList<float>? Weights { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Dbsf" /> class.
        /// </summary>
        /// <param name="weights">
        /// Weights for each prefetch source. Normalized scores of each prefetch are multiplied by its weight before being summed. Higher weight gives more influence on the final ranking. If not specified, all prefetches are weighted equally. The number of weights should match the number of prefetches. Weights must be non-negative.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Dbsf(
            global::System.Collections.Generic.IList<float>? weights)
        {
            this.Weights = weights;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Dbsf" /> class.
        /// </summary>
        public Dbsf()
        {
        }

    }
}