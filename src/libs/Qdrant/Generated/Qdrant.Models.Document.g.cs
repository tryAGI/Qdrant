
#nullable enable

namespace Qdrant
{
    /// <summary>
    /// Text document to be embedded into a vector by the specified model.<br/>
    /// The `qdrant/bm25` model is computed by Qdrant itself and works everywhere. Other models require Qdrant Cloud Inference.
    /// </summary>
    public sealed partial class Document
    {
        /// <summary>
        /// Text of the document. This field will be used as input for the embedding model.<br/>
        /// Example: This is a document text
        /// </summary>
        /// <example>This is a document text</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Name of the model used to generate the vector. List of available models depends on a provider.<br/>
        /// Example: jinaai/jina-embeddings-v2-base-en
        /// </summary>
        /// <example>jinaai/jina-embeddings-v2-base-en</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Additional options for the model. For the `qdrant/bm25` model, these are the BM25 parameters. For other models, they are passed to the inference service as-is; see model cards for available options.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("options")]
        public global::Qdrant.DocumentOptions? Options { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Document" /> class.
        /// </summary>
        /// <param name="text">
        /// Text of the document. This field will be used as input for the embedding model.<br/>
        /// Example: This is a document text
        /// </param>
        /// <param name="model">
        /// Name of the model used to generate the vector. List of available models depends on a provider.<br/>
        /// Example: jinaai/jina-embeddings-v2-base-en
        /// </param>
        /// <param name="options">
        /// Additional options for the model. For the `qdrant/bm25` model, these are the BM25 parameters. For other models, they are passed to the inference service as-is; see model cards for available options.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Document(
            string text,
            string model,
            global::Qdrant.DocumentOptions? options)
        {
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Options = options;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Document" /> class.
        /// </summary>
        public Document()
        {
        }

    }
}