
#nullable enable

namespace Qdrant
{
    /// <summary>
    /// Category of an error of a single query in a batch<br/>
    /// * `point_not_found` - a point referenced by the query (e.g. as a recommend example) does not exist * `not_found` - some other object referenced by the query does not exist * `bad_request` - the query is invalid * `other` - any other error
    /// </summary>
    public enum QueryBatchErrorCode
    {
        /// <summary>
        ///
        /// </summary>
        BadRequest,
        /// <summary>
        ///
        /// </summary>
        NotFound,
        /// <summary>
        ///
        /// </summary>
        Other,
        /// <summary>
        ///
        /// </summary>
        PointNotFound,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QueryBatchErrorCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryBatchErrorCode value)
        {
            return value switch
            {
                QueryBatchErrorCode.BadRequest => "bad_request",
                QueryBatchErrorCode.NotFound => "not_found",
                QueryBatchErrorCode.Other => "other",
                QueryBatchErrorCode.PointNotFound => "point_not_found",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryBatchErrorCode? ToEnum(string value)
        {
            return value switch
            {
                "bad_request" => QueryBatchErrorCode.BadRequest,
                "not_found" => QueryBatchErrorCode.NotFound,
                "other" => QueryBatchErrorCode.Other,
                "point_not_found" => QueryBatchErrorCode.PointNotFound,
                _ => null,
            };
        }
    }
}