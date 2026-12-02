#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Qdrant
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct Query : global::System.IEquatable<Query>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qdrant.NearestQuery? Nearest { get; init; }
#else
        public global::Qdrant.NearestQuery? Nearest { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Nearest))]
#endif
        public bool IsNearest => Nearest != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickNearest(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qdrant.NearestQuery? value)
        {
            value = Nearest;
            return IsNearest;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qdrant.NearestQuery PickNearest() => Nearest is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Nearest' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qdrant.RecommendQuery? Recommend { get; init; }
#else
        public global::Qdrant.RecommendQuery? Recommend { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Recommend))]
#endif
        public bool IsRecommend => Recommend != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRecommend(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qdrant.RecommendQuery? value)
        {
            value = Recommend;
            return IsRecommend;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qdrant.RecommendQuery PickRecommend() => Recommend is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Recommend' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qdrant.DiscoverQuery? Discover { get; init; }
#else
        public global::Qdrant.DiscoverQuery? Discover { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Discover))]
#endif
        public bool IsDiscover => Discover != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDiscover(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qdrant.DiscoverQuery? value)
        {
            value = Discover;
            return IsDiscover;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qdrant.DiscoverQuery PickDiscover() => Discover is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Discover' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qdrant.ContextQuery? Context { get; init; }
#else
        public global::Qdrant.ContextQuery? Context { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Context))]
#endif
        public bool IsContext => Context != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickContext(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qdrant.ContextQuery? value)
        {
            value = Context;
            return IsContext;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qdrant.ContextQuery PickContext() => Context is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Context' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qdrant.OrderByQuery? OrderBy { get; init; }
#else
        public global::Qdrant.OrderByQuery? OrderBy { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OrderBy))]
#endif
        public bool IsOrderBy => OrderBy != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOrderBy(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qdrant.OrderByQuery? value)
        {
            value = OrderBy;
            return IsOrderBy;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qdrant.OrderByQuery PickOrderBy() => OrderBy is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OrderBy' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qdrant.FusionQuery? Fusion { get; init; }
#else
        public global::Qdrant.FusionQuery? Fusion { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Fusion))]
#endif
        public bool IsFusion => Fusion != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFusion(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qdrant.FusionQuery? value)
        {
            value = Fusion;
            return IsFusion;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qdrant.FusionQuery PickFusion() => Fusion is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Fusion' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qdrant.RrfQuery? Rrf { get; init; }
#else
        public global::Qdrant.RrfQuery? Rrf { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Rrf))]
#endif
        public bool IsRrf => Rrf != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRrf(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qdrant.RrfQuery? value)
        {
            value = Rrf;
            return IsRrf;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qdrant.RrfQuery PickRrf() => Rrf is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Rrf' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qdrant.DbsfQuery? Dbsf { get; init; }
#else
        public global::Qdrant.DbsfQuery? Dbsf { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Dbsf))]
#endif
        public bool IsDbsf => Dbsf != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDbsf(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qdrant.DbsfQuery? value)
        {
            value = Dbsf;
            return IsDbsf;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qdrant.DbsfQuery PickDbsf() => Dbsf is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Dbsf' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qdrant.FormulaQuery? Formula { get; init; }
#else
        public global::Qdrant.FormulaQuery? Formula { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Formula))]
#endif
        public bool IsFormula => Formula != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFormula(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qdrant.FormulaQuery? value)
        {
            value = Formula;
            return IsFormula;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qdrant.FormulaQuery PickFormula() => Formula is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Formula' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qdrant.SampleQuery? Sample { get; init; }
#else
        public global::Qdrant.SampleQuery? Sample { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Sample))]
#endif
        public bool IsSample => Sample != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSample(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qdrant.SampleQuery? value)
        {
            value = Sample;
            return IsSample;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qdrant.SampleQuery PickSample() => Sample is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Sample' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qdrant.RelevanceFeedbackQuery? RelevanceFeedback { get; init; }
#else
        public global::Qdrant.RelevanceFeedbackQuery? RelevanceFeedback { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RelevanceFeedback))]
#endif
        public bool IsRelevanceFeedback => RelevanceFeedback != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRelevanceFeedback(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qdrant.RelevanceFeedbackQuery? value)
        {
            value = RelevanceFeedback;
            return IsRelevanceFeedback;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qdrant.RelevanceFeedbackQuery PickRelevanceFeedback() => RelevanceFeedback is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RelevanceFeedback' but the value was {ToString()}.");

        /// <summary>
        /// Rank by BM25 over the text index of the payload field named by `using`, which must have `scoring` set. A point scores when it holds any of the query's terms: required or excluded terms belong in the request's `filter`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Qdrant.TextQuery? Text { get; init; }
#else
        public global::Qdrant.TextQuery? Text { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Text))]
#endif
        public bool IsText => Text != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Qdrant.TextQuery? value)
        {
            value = Text;
            return IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Qdrant.TextQuery PickText() => Text is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Text' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Query(global::Qdrant.NearestQuery value) => new Query((global::Qdrant.NearestQuery?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qdrant.NearestQuery?(Query @this) => @this.Nearest;

        /// <summary>
        ///
        /// </summary>
        public Query(global::Qdrant.NearestQuery? value)
        {
            Nearest = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Query FromNearest(global::Qdrant.NearestQuery? value) => new Query(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Query(global::Qdrant.RecommendQuery value) => new Query((global::Qdrant.RecommendQuery?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qdrant.RecommendQuery?(Query @this) => @this.Recommend;

        /// <summary>
        ///
        /// </summary>
        public Query(global::Qdrant.RecommendQuery? value)
        {
            Recommend = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Query FromRecommend(global::Qdrant.RecommendQuery? value) => new Query(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Query(global::Qdrant.DiscoverQuery value) => new Query((global::Qdrant.DiscoverQuery?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qdrant.DiscoverQuery?(Query @this) => @this.Discover;

        /// <summary>
        ///
        /// </summary>
        public Query(global::Qdrant.DiscoverQuery? value)
        {
            Discover = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Query FromDiscover(global::Qdrant.DiscoverQuery? value) => new Query(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Query(global::Qdrant.ContextQuery value) => new Query((global::Qdrant.ContextQuery?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qdrant.ContextQuery?(Query @this) => @this.Context;

        /// <summary>
        ///
        /// </summary>
        public Query(global::Qdrant.ContextQuery? value)
        {
            Context = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Query FromContext(global::Qdrant.ContextQuery? value) => new Query(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Query(global::Qdrant.OrderByQuery value) => new Query((global::Qdrant.OrderByQuery?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qdrant.OrderByQuery?(Query @this) => @this.OrderBy;

        /// <summary>
        ///
        /// </summary>
        public Query(global::Qdrant.OrderByQuery? value)
        {
            OrderBy = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Query FromOrderBy(global::Qdrant.OrderByQuery? value) => new Query(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Query(global::Qdrant.FusionQuery value) => new Query((global::Qdrant.FusionQuery?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qdrant.FusionQuery?(Query @this) => @this.Fusion;

        /// <summary>
        ///
        /// </summary>
        public Query(global::Qdrant.FusionQuery? value)
        {
            Fusion = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Query FromFusion(global::Qdrant.FusionQuery? value) => new Query(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Query(global::Qdrant.RrfQuery value) => new Query((global::Qdrant.RrfQuery?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qdrant.RrfQuery?(Query @this) => @this.Rrf;

        /// <summary>
        ///
        /// </summary>
        public Query(global::Qdrant.RrfQuery? value)
        {
            Rrf = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Query FromRrf(global::Qdrant.RrfQuery? value) => new Query(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Query(global::Qdrant.DbsfQuery value) => new Query((global::Qdrant.DbsfQuery?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qdrant.DbsfQuery?(Query @this) => @this.Dbsf;

        /// <summary>
        ///
        /// </summary>
        public Query(global::Qdrant.DbsfQuery? value)
        {
            Dbsf = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Query FromDbsf(global::Qdrant.DbsfQuery? value) => new Query(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Query(global::Qdrant.FormulaQuery value) => new Query((global::Qdrant.FormulaQuery?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qdrant.FormulaQuery?(Query @this) => @this.Formula;

        /// <summary>
        ///
        /// </summary>
        public Query(global::Qdrant.FormulaQuery? value)
        {
            Formula = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Query FromFormula(global::Qdrant.FormulaQuery? value) => new Query(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Query(global::Qdrant.SampleQuery value) => new Query((global::Qdrant.SampleQuery?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qdrant.SampleQuery?(Query @this) => @this.Sample;

        /// <summary>
        ///
        /// </summary>
        public Query(global::Qdrant.SampleQuery? value)
        {
            Sample = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Query FromSample(global::Qdrant.SampleQuery? value) => new Query(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Query(global::Qdrant.RelevanceFeedbackQuery value) => new Query((global::Qdrant.RelevanceFeedbackQuery?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qdrant.RelevanceFeedbackQuery?(Query @this) => @this.RelevanceFeedback;

        /// <summary>
        ///
        /// </summary>
        public Query(global::Qdrant.RelevanceFeedbackQuery? value)
        {
            RelevanceFeedback = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Query FromRelevanceFeedback(global::Qdrant.RelevanceFeedbackQuery? value) => new Query(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Query(global::Qdrant.TextQuery value) => new Query((global::Qdrant.TextQuery?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Qdrant.TextQuery?(Query @this) => @this.Text;

        /// <summary>
        ///
        /// </summary>
        public Query(global::Qdrant.TextQuery? value)
        {
            Text = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Query FromText(global::Qdrant.TextQuery? value) => new Query(value);

        /// <summary>
        ///
        /// </summary>
        public Query(
            global::Qdrant.NearestQuery? nearest,
            global::Qdrant.RecommendQuery? recommend,
            global::Qdrant.DiscoverQuery? discover,
            global::Qdrant.ContextQuery? context,
            global::Qdrant.OrderByQuery? orderBy,
            global::Qdrant.FusionQuery? fusion,
            global::Qdrant.RrfQuery? rrf,
            global::Qdrant.DbsfQuery? dbsf,
            global::Qdrant.FormulaQuery? formula,
            global::Qdrant.SampleQuery? sample,
            global::Qdrant.RelevanceFeedbackQuery? relevanceFeedback,
            global::Qdrant.TextQuery? text
            )
        {
            Nearest = nearest;
            Recommend = recommend;
            Discover = discover;
            Context = context;
            OrderBy = orderBy;
            Fusion = fusion;
            Rrf = rrf;
            Dbsf = dbsf;
            Formula = formula;
            Sample = sample;
            RelevanceFeedback = relevanceFeedback;
            Text = text;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Text as object ??
            RelevanceFeedback as object ??
            Sample as object ??
            Formula as object ??
            Dbsf as object ??
            Rrf as object ??
            Fusion as object ??
            OrderBy as object ??
            Context as object ??
            Discover as object ??
            Recommend as object ??
            Nearest as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Nearest?.ToString() ??
            Recommend?.ToString() ??
            Discover?.ToString() ??
            Context?.ToString() ??
            OrderBy?.ToString() ??
            Fusion?.ToString() ??
            Rrf?.ToString() ??
            Dbsf?.ToString() ??
            Formula?.ToString() ??
            Sample?.ToString() ??
            RelevanceFeedback?.ToString() ??
            Text?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsNearest || IsRecommend || IsDiscover || IsContext || IsOrderBy || IsFusion || IsRrf || IsDbsf || IsFormula || IsSample || IsRelevanceFeedback || IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Qdrant.NearestQuery, TResult>? nearest = null,
            global::System.Func<global::Qdrant.RecommendQuery, TResult>? recommend = null,
            global::System.Func<global::Qdrant.DiscoverQuery, TResult>? discover = null,
            global::System.Func<global::Qdrant.ContextQuery, TResult>? context = null,
            global::System.Func<global::Qdrant.OrderByQuery, TResult>? orderBy = null,
            global::System.Func<global::Qdrant.FusionQuery, TResult>? fusion = null,
            global::System.Func<global::Qdrant.RrfQuery, TResult>? rrf = null,
            global::System.Func<global::Qdrant.DbsfQuery, TResult>? dbsf = null,
            global::System.Func<global::Qdrant.FormulaQuery, TResult>? formula = null,
            global::System.Func<global::Qdrant.SampleQuery, TResult>? sample = null,
            global::System.Func<global::Qdrant.RelevanceFeedbackQuery, TResult>? relevanceFeedback = null,
            global::System.Func<global::Qdrant.TextQuery, TResult>? text = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Nearest is { } __value0 && nearest != null)
            {
                return nearest(__value0);
            }
            else if (Recommend is { } __value1 && recommend != null)
            {
                return recommend(__value1);
            }
            else if (Discover is { } __value2 && discover != null)
            {
                return discover(__value2);
            }
            else if (Context is { } __value3 && context != null)
            {
                return context(__value3);
            }
            else if (OrderBy is { } __value4 && orderBy != null)
            {
                return orderBy(__value4);
            }
            else if (Fusion is { } __value5 && fusion != null)
            {
                return fusion(__value5);
            }
            else if (Rrf is { } __value6 && rrf != null)
            {
                return rrf(__value6);
            }
            else if (Dbsf is { } __value7 && dbsf != null)
            {
                return dbsf(__value7);
            }
            else if (Formula is { } __value8 && formula != null)
            {
                return formula(__value8);
            }
            else if (Sample is { } __value9 && sample != null)
            {
                return sample(__value9);
            }
            else if (RelevanceFeedback is { } __value10 && relevanceFeedback != null)
            {
                return relevanceFeedback(__value10);
            }
            else if (Text is { } __value11 && text != null)
            {
                return text(__value11);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Qdrant.NearestQuery>? nearest = null,

            global::System.Action<global::Qdrant.RecommendQuery>? recommend = null,

            global::System.Action<global::Qdrant.DiscoverQuery>? discover = null,

            global::System.Action<global::Qdrant.ContextQuery>? context = null,

            global::System.Action<global::Qdrant.OrderByQuery>? orderBy = null,

            global::System.Action<global::Qdrant.FusionQuery>? fusion = null,

            global::System.Action<global::Qdrant.RrfQuery>? rrf = null,

            global::System.Action<global::Qdrant.DbsfQuery>? dbsf = null,

            global::System.Action<global::Qdrant.FormulaQuery>? formula = null,

            global::System.Action<global::Qdrant.SampleQuery>? sample = null,

            global::System.Action<global::Qdrant.RelevanceFeedbackQuery>? relevanceFeedback = null,

            global::System.Action<global::Qdrant.TextQuery>? text = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Nearest is { } __value0)
            {
                nearest?.Invoke(__value0);
            }
            else if (Recommend is { } __value1)
            {
                recommend?.Invoke(__value1);
            }
            else if (Discover is { } __value2)
            {
                discover?.Invoke(__value2);
            }
            else if (Context is { } __value3)
            {
                context?.Invoke(__value3);
            }
            else if (OrderBy is { } __value4)
            {
                orderBy?.Invoke(__value4);
            }
            else if (Fusion is { } __value5)
            {
                fusion?.Invoke(__value5);
            }
            else if (Rrf is { } __value6)
            {
                rrf?.Invoke(__value6);
            }
            else if (Dbsf is { } __value7)
            {
                dbsf?.Invoke(__value7);
            }
            else if (Formula is { } __value8)
            {
                formula?.Invoke(__value8);
            }
            else if (Sample is { } __value9)
            {
                sample?.Invoke(__value9);
            }
            else if (RelevanceFeedback is { } __value10)
            {
                relevanceFeedback?.Invoke(__value10);
            }
            else if (Text is { } __value11)
            {
                text?.Invoke(__value11);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Qdrant.NearestQuery>? nearest = null,
            global::System.Action<global::Qdrant.RecommendQuery>? recommend = null,
            global::System.Action<global::Qdrant.DiscoverQuery>? discover = null,
            global::System.Action<global::Qdrant.ContextQuery>? context = null,
            global::System.Action<global::Qdrant.OrderByQuery>? orderBy = null,
            global::System.Action<global::Qdrant.FusionQuery>? fusion = null,
            global::System.Action<global::Qdrant.RrfQuery>? rrf = null,
            global::System.Action<global::Qdrant.DbsfQuery>? dbsf = null,
            global::System.Action<global::Qdrant.FormulaQuery>? formula = null,
            global::System.Action<global::Qdrant.SampleQuery>? sample = null,
            global::System.Action<global::Qdrant.RelevanceFeedbackQuery>? relevanceFeedback = null,
            global::System.Action<global::Qdrant.TextQuery>? text = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Nearest is { } __value0)
            {
                nearest?.Invoke(__value0);
            }
            else if (Recommend is { } __value1)
            {
                recommend?.Invoke(__value1);
            }
            else if (Discover is { } __value2)
            {
                discover?.Invoke(__value2);
            }
            else if (Context is { } __value3)
            {
                context?.Invoke(__value3);
            }
            else if (OrderBy is { } __value4)
            {
                orderBy?.Invoke(__value4);
            }
            else if (Fusion is { } __value5)
            {
                fusion?.Invoke(__value5);
            }
            else if (Rrf is { } __value6)
            {
                rrf?.Invoke(__value6);
            }
            else if (Dbsf is { } __value7)
            {
                dbsf?.Invoke(__value7);
            }
            else if (Formula is { } __value8)
            {
                formula?.Invoke(__value8);
            }
            else if (Sample is { } __value9)
            {
                sample?.Invoke(__value9);
            }
            else if (RelevanceFeedback is { } __value10)
            {
                relevanceFeedback?.Invoke(__value10);
            }
            else if (Text is { } __value11)
            {
                text?.Invoke(__value11);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Nearest,
                typeof(global::Qdrant.NearestQuery),
                Recommend,
                typeof(global::Qdrant.RecommendQuery),
                Discover,
                typeof(global::Qdrant.DiscoverQuery),
                Context,
                typeof(global::Qdrant.ContextQuery),
                OrderBy,
                typeof(global::Qdrant.OrderByQuery),
                Fusion,
                typeof(global::Qdrant.FusionQuery),
                Rrf,
                typeof(global::Qdrant.RrfQuery),
                Dbsf,
                typeof(global::Qdrant.DbsfQuery),
                Formula,
                typeof(global::Qdrant.FormulaQuery),
                Sample,
                typeof(global::Qdrant.SampleQuery),
                RelevanceFeedback,
                typeof(global::Qdrant.RelevanceFeedbackQuery),
                Text,
                typeof(global::Qdrant.TextQuery),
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
        public bool Equals(Query other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Qdrant.NearestQuery?>.Default.Equals(Nearest, other.Nearest) &&
                global::System.Collections.Generic.EqualityComparer<global::Qdrant.RecommendQuery?>.Default.Equals(Recommend, other.Recommend) &&
                global::System.Collections.Generic.EqualityComparer<global::Qdrant.DiscoverQuery?>.Default.Equals(Discover, other.Discover) &&
                global::System.Collections.Generic.EqualityComparer<global::Qdrant.ContextQuery?>.Default.Equals(Context, other.Context) &&
                global::System.Collections.Generic.EqualityComparer<global::Qdrant.OrderByQuery?>.Default.Equals(OrderBy, other.OrderBy) &&
                global::System.Collections.Generic.EqualityComparer<global::Qdrant.FusionQuery?>.Default.Equals(Fusion, other.Fusion) &&
                global::System.Collections.Generic.EqualityComparer<global::Qdrant.RrfQuery?>.Default.Equals(Rrf, other.Rrf) &&
                global::System.Collections.Generic.EqualityComparer<global::Qdrant.DbsfQuery?>.Default.Equals(Dbsf, other.Dbsf) &&
                global::System.Collections.Generic.EqualityComparer<global::Qdrant.FormulaQuery?>.Default.Equals(Formula, other.Formula) &&
                global::System.Collections.Generic.EqualityComparer<global::Qdrant.SampleQuery?>.Default.Equals(Sample, other.Sample) &&
                global::System.Collections.Generic.EqualityComparer<global::Qdrant.RelevanceFeedbackQuery?>.Default.Equals(RelevanceFeedback, other.RelevanceFeedback) &&
                global::System.Collections.Generic.EqualityComparer<global::Qdrant.TextQuery?>.Default.Equals(Text, other.Text)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Query obj1, Query obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Query>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Query obj1, Query obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Query o && Equals(o);
        }
    }
}
