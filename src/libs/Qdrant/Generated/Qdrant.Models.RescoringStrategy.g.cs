
#nullable enable

namespace Qdrant
{
    /// <summary>
    /// How a search that rescores quantized results with the original vectors splits the rescoring work across the segments of a shard.<br/>
    /// Transitional setting: it lets existing collections keep their search results while new collections use `by_shard`. It is expected to be deprecated in a future release.<br/>
    /// * `auto` - Not chosen by the user: the strategy recommended by this Qdrant version. `by_shard`, except that a segment whose original vectors are kept in RAM (not `memory: cold`) rescores by itself its probabilistic share of `oversampling * limit`, when the search is sampled over several segments. Default for new collections. Not shown in collection info.<br/>
    /// * `by_segment` - Each segment returns up to `limit` points, raised to `hnsw_ef`, and rescores `oversampling` times that many candidates. A shard with many segments reads many more original vectors than `oversampling * limit`. Collections created before this setting existed use it.<br/>
    /// * `by_shard` - `oversampling` applies to the shard: segments return their best candidates by quantized score, the shard keeps the best `oversampling * limit` of them and rescores only those with the original vectors.
    /// </summary>
    public enum RescoringStrategy
    {
        /// <summary>
        /// the strategy recommended by this Qdrant version. `by_shard`, except that a segment whose original vectors are kept in RAM (not `memory: cold`) rescores by itself its probabilistic share of `oversampling * limit`, when the search is sampled over several segments. Default for new collections. Not shown in collection info.
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        BySegment,
        /// <summary>
        /// it lets existing collections keep their search results while new collections use `by_shard`. It is expected to be deprecated in a future release.
        /// </summary>
        ByShard,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RescoringStrategyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RescoringStrategy value)
        {
            return value switch
            {
                RescoringStrategy.Auto => "auto",
                RescoringStrategy.BySegment => "by_segment",
                RescoringStrategy.ByShard => "by_shard",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RescoringStrategy? ToEnum(string value)
        {
            return value switch
            {
                "auto" => RescoringStrategy.Auto,
                "by_segment" => RescoringStrategy.BySegment,
                "by_shard" => RescoringStrategy.ByShard,
                _ => null,
            };
        }
    }
}