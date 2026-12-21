#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Qdrant
{
    /// <summary>
    /// Options for returning the score of each point in every prefetch of the request.
    /// </summary>
    public readonly partial struct WithPrefetchScores : global::System.IEquatable<WithPrefetchScores>
    {
        /// <summary>
        /// If `true` - return the scores of each prefetch, If `false` - do not return them
        /// </summary>
#if NET6_0_OR_GREATER
        public bool? WithPrefetchScoresVariant1 { get; init; }
#else
        public bool? WithPrefetchScoresVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WithPrefetchScoresVariant1))]
#endif
        public bool IsWithPrefetchScoresVariant1 => WithPrefetchScoresVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWithPrefetchScoresVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out bool? value)
        {
            value = WithPrefetchScoresVariant1;
            return IsWithPrefetchScoresVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public bool PickWithPrefetchScoresVariant1() => WithPrefetchScoresVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WithPrefetchScoresVariant1' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator WithPrefetchScores(bool value) => new WithPrefetchScores((bool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator bool?(WithPrefetchScores @this) => @this.WithPrefetchScoresVariant1;

        /// <summary>
        ///
        /// </summary>
        public WithPrefetchScores(bool? value)
        {
            WithPrefetchScoresVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WithPrefetchScores FromWithPrefetchScoresVariant1(bool? value) => new WithPrefetchScores(value);

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            WithPrefetchScoresVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            WithPrefetchScoresVariant1?.ToString().ToLowerInvariant()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsWithPrefetchScoresVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<bool?, TResult>? withPrefetchScoresVariant1 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (WithPrefetchScoresVariant1 is { } __value0 && withPrefetchScoresVariant1 != null)
            {
                return withPrefetchScoresVariant1(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<bool?>? withPrefetchScoresVariant1 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (WithPrefetchScoresVariant1 is { } __value0)
            {
                withPrefetchScoresVariant1?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<bool?>? withPrefetchScoresVariant1 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (WithPrefetchScoresVariant1 is { } __value0)
            {
                withPrefetchScoresVariant1?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                WithPrefetchScoresVariant1,
                typeof(bool),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(WithPrefetchScores other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<bool?>.Default.Equals(WithPrefetchScoresVariant1, other.WithPrefetchScoresVariant1)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(WithPrefetchScores obj1, WithPrefetchScores obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<WithPrefetchScores>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(WithPrefetchScores obj1, WithPrefetchScores obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is WithPrefetchScores o && Equals(o);
        }
    }
}
