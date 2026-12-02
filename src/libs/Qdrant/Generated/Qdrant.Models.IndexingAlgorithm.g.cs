
#nullable enable

namespace Qdrant
{
    /// <summary>
    /// Algorithm that builds the HNSW graph. Searches work the same way on graphs built by any of them.<br/>
    /// * `auto` - Pick per segment: PiPNN for the main graph of large segments with vectors it supports, HNSW otherwise. Default.<br/>
    /// * `hnsw` - Insert the points one by one into the graph. `ef_construct` controls the quality.
    /// </summary>
    public enum IndexingAlgorithm
    {
        /// <summary>
        /// PiPNN for the main graph of large segments with vectors it supports, HNSW otherwise. Default.
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Hnsw,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class IndexingAlgorithmExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this IndexingAlgorithm value)
        {
            return value switch
            {
                IndexingAlgorithm.Auto => "auto",
                IndexingAlgorithm.Hnsw => "hnsw",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static IndexingAlgorithm? ToEnum(string value)
        {
            return value switch
            {
                "auto" => IndexingAlgorithm.Auto,
                "hnsw" => IndexingAlgorithm.Hnsw,
                _ => null,
            };
        }
    }
}