
#nullable enable

namespace Qdrant
{
    /// <summary>
    /// Defines how an error in one of the queries of a batch affects the whole batch<br/>
    /// * `fail_batch` - default, an error in any query fails the whole batch request * `fail_query` - an error caused by a query itself (e.g. a referenced point is not found) fails only that query. Its result is returned with empty `points` and the `error` field set, other queries are executed normally. Errors not related to a specific query (e.g. timeout, unavailable shards, strict mode) still fail the whole batch.
    /// </summary>
    public enum BatchErrorMode
    {
        /// <summary>
        ///
        /// </summary>
        FailBatch,
        /// <summary>
        ///
        /// </summary>
        FailQuery,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BatchErrorModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchErrorMode value)
        {
            return value switch
            {
                BatchErrorMode.FailBatch => "fail_batch",
                BatchErrorMode.FailQuery => "fail_query",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchErrorMode? ToEnum(string value)
        {
            return value switch
            {
                "fail_batch" => BatchErrorMode.FailBatch,
                "fail_query" => BatchErrorMode.FailQuery,
                _ => null,
            };
        }
    }
}