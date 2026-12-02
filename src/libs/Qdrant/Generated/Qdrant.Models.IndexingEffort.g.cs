
#nullable enable

namespace Qdrant
{
    /// <summary>
    /// How much work the graph build may spend on quality. Higher efforts take longer to build and give more accurate searches.<br/>
    /// Sets the parameters of graphs built by PiPNN, and the default `ef_construct` of graphs built by HNSW. An `ef_construct` set explicitly takes precedence.
    /// </summary>
    public enum IndexingEffort
    {
        /// <summary>
        ///
        /// </summary>
        High,
        /// <summary>
        ///
        /// </summary>
        Low,
        /// <summary>
        ///
        /// </summary>
        Medium,
        /// <summary>
        ///
        /// </summary>
        Xhigh,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class IndexingEffortExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this IndexingEffort value)
        {
            return value switch
            {
                IndexingEffort.High => "high",
                IndexingEffort.Low => "low",
                IndexingEffort.Medium => "medium",
                IndexingEffort.Xhigh => "xhigh",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static IndexingEffort? ToEnum(string value)
        {
            return value switch
            {
                "high" => IndexingEffort.High,
                "low" => IndexingEffort.Low,
                "medium" => IndexingEffort.Medium,
                "xhigh" => IndexingEffort.Xhigh,
                _ => null,
            };
        }
    }
}