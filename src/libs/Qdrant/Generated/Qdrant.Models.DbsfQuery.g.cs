
#nullable enable

namespace Qdrant
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DbsfQuery
    {
        /// <summary>
        /// Parameters for Distribution-Based Score Fusion
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dbsf")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qdrant.Dbsf Dbsf { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DbsfQuery" /> class.
        /// </summary>
        /// <param name="dbsf">
        /// Parameters for Distribution-Based Score Fusion
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DbsfQuery(
            global::Qdrant.Dbsf dbsf)
        {
            this.Dbsf = dbsf ?? throw new global::System.ArgumentNullException(nameof(dbsf));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DbsfQuery" /> class.
        /// </summary>
        public DbsfQuery()
        {
        }

    }
}