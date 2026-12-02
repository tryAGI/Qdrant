#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Qdrant.JsonConverters
{
    /// <inheritdoc />
    public class QueryJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Qdrant.Query>
    {
        /// <inheritdoc />
        public override global::Qdrant.Query Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            using var __jsonDocument = global::System.Text.Json.JsonDocument.ParseValue(ref reader);
            var __rawJson = __jsonDocument.RootElement.GetRawText();
            var __jsonProps = new global::System.Collections.Generic.HashSet<string>();
            if (__jsonDocument.RootElement.ValueKind == global::System.Text.Json.JsonValueKind.Object)
            {
                foreach (var __jsonProp in __jsonDocument.RootElement.EnumerateObject())
                {
                    __jsonProps.Add(__jsonProp.Name);
                    if (__jsonProp.Value.ValueKind == global::System.Text.Json.JsonValueKind.Object)
                    {
                        foreach (var __nestedJsonProp in __jsonProp.Value.EnumerateObject())
                        {
                            __jsonProps.Add(__jsonProp.Name + "." + __nestedJsonProp.Name);
                        }
                    }

                }
            }

            var __score0 = 0;
            if (__jsonProps.Contains("mmr")) __score0++;
            if (__jsonProps.Contains("nearest")) __score0++;
            var __score1 = 0;
            if (__jsonProps.Contains("recommend")) __score1++;
            if (__jsonProps.Contains("recommend.negative")) __score1++;
            if (__jsonProps.Contains("recommend.positive")) __score1++;
            if (__jsonProps.Contains("recommend.strategy")) __score1++;
            var __score2 = 0;
            if (__jsonProps.Contains("discover")) __score2++;
            if (__jsonProps.Contains("discover.context")) __score2++;
            if (__jsonProps.Contains("discover.target")) __score2++;
            var __score3 = 0;
            if (__jsonProps.Contains("context")) __score3++;
            var __score4 = 0;
            if (__jsonProps.Contains("order_by")) __score4++;
            var __score5 = 0;
            if (__jsonProps.Contains("fusion")) __score5++;
            var __score6 = 0;
            if (__jsonProps.Contains("rrf")) __score6++;
            if (__jsonProps.Contains("rrf.k")) __score6++;
            if (__jsonProps.Contains("rrf.weights")) __score6++;
            var __score7 = 0;
            if (__jsonProps.Contains("dbsf")) __score7++;
            if (__jsonProps.Contains("dbsf.weights")) __score7++;
            var __score8 = 0;
            if (__jsonProps.Contains("defaults")) __score8++;
            if (__jsonProps.Contains("formula")) __score8++;
            var __score9 = 0;
            if (__jsonProps.Contains("sample")) __score9++;
            var __score10 = 0;
            if (__jsonProps.Contains("relevance_feedback")) __score10++;
            if (__jsonProps.Contains("relevance_feedback.feedback")) __score10++;
            if (__jsonProps.Contains("relevance_feedback.strategy")) __score10++;
            if (__jsonProps.Contains("relevance_feedback.target")) __score10++;
            var __score11 = 0;
            if (__jsonProps.Contains("text")) __score11++;
            var __bestScore = 0;
            var __bestIndex = -1;
            if (__score0 > __bestScore) { __bestScore = __score0; __bestIndex = 0; }
            if (__score1 > __bestScore) { __bestScore = __score1; __bestIndex = 1; }
            if (__score2 > __bestScore) { __bestScore = __score2; __bestIndex = 2; }
            if (__score3 > __bestScore) { __bestScore = __score3; __bestIndex = 3; }
            if (__score4 > __bestScore) { __bestScore = __score4; __bestIndex = 4; }
            if (__score5 > __bestScore) { __bestScore = __score5; __bestIndex = 5; }
            if (__score6 > __bestScore) { __bestScore = __score6; __bestIndex = 6; }
            if (__score7 > __bestScore) { __bestScore = __score7; __bestIndex = 7; }
            if (__score8 > __bestScore) { __bestScore = __score8; __bestIndex = 8; }
            if (__score9 > __bestScore) { __bestScore = __score9; __bestIndex = 9; }
            if (__score10 > __bestScore) { __bestScore = __score10; __bestIndex = 10; }
            if (__score11 > __bestScore) { __bestScore = __score11; __bestIndex = 11; }

            global::Qdrant.NearestQuery? nearest = default;
            global::Qdrant.RecommendQuery? recommend = default;
            global::Qdrant.DiscoverQuery? discover = default;
            global::Qdrant.ContextQuery? context = default;
            global::Qdrant.OrderByQuery? orderBy = default;
            global::Qdrant.FusionQuery? fusion = default;
            global::Qdrant.RrfQuery? rrf = default;
            global::Qdrant.DbsfQuery? dbsf = default;
            global::Qdrant.FormulaQuery? formula = default;
            global::Qdrant.SampleQuery? sample = default;
            global::Qdrant.RelevanceFeedbackQuery? relevanceFeedback = default;
            global::Qdrant.TextQuery? text = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.NearestQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.NearestQuery> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.NearestQuery).Name}");
                        nearest = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 1)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.RecommendQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.RecommendQuery> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.RecommendQuery).Name}");
                        recommend = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 2)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.DiscoverQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.DiscoverQuery> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.DiscoverQuery).Name}");
                        discover = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 3)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.ContextQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.ContextQuery> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.ContextQuery).Name}");
                        context = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 4)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.OrderByQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.OrderByQuery> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.OrderByQuery).Name}");
                        orderBy = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 5)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.FusionQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.FusionQuery> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.FusionQuery).Name}");
                        fusion = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 6)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.RrfQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.RrfQuery> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.RrfQuery).Name}");
                        rrf = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 7)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.DbsfQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.DbsfQuery> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.DbsfQuery).Name}");
                        dbsf = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 8)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.FormulaQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.FormulaQuery> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.FormulaQuery).Name}");
                        formula = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 9)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.SampleQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.SampleQuery> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.SampleQuery).Name}");
                        sample = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 10)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.RelevanceFeedbackQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.RelevanceFeedbackQuery> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.RelevanceFeedbackQuery).Name}");
                        relevanceFeedback = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 11)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.TextQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.TextQuery> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.TextQuery).Name}");
                        text = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
            }

            if (nearest == null && recommend == null && discover == null && context == null && orderBy == null && fusion == null && rrf == null && dbsf == null && formula == null && sample == null && relevanceFeedback == null && text == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.NearestQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.NearestQuery> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.NearestQuery).Name}");
                    nearest = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (nearest == null && recommend == null && discover == null && context == null && orderBy == null && fusion == null && rrf == null && dbsf == null && formula == null && sample == null && relevanceFeedback == null && text == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.RecommendQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.RecommendQuery> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.RecommendQuery).Name}");
                    recommend = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (nearest == null && recommend == null && discover == null && context == null && orderBy == null && fusion == null && rrf == null && dbsf == null && formula == null && sample == null && relevanceFeedback == null && text == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.DiscoverQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.DiscoverQuery> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.DiscoverQuery).Name}");
                    discover = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (nearest == null && recommend == null && discover == null && context == null && orderBy == null && fusion == null && rrf == null && dbsf == null && formula == null && sample == null && relevanceFeedback == null && text == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.ContextQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.ContextQuery> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.ContextQuery).Name}");
                    context = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (nearest == null && recommend == null && discover == null && context == null && orderBy == null && fusion == null && rrf == null && dbsf == null && formula == null && sample == null && relevanceFeedback == null && text == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.OrderByQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.OrderByQuery> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.OrderByQuery).Name}");
                    orderBy = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (nearest == null && recommend == null && discover == null && context == null && orderBy == null && fusion == null && rrf == null && dbsf == null && formula == null && sample == null && relevanceFeedback == null && text == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.FusionQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.FusionQuery> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.FusionQuery).Name}");
                    fusion = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (nearest == null && recommend == null && discover == null && context == null && orderBy == null && fusion == null && rrf == null && dbsf == null && formula == null && sample == null && relevanceFeedback == null && text == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.RrfQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.RrfQuery> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.RrfQuery).Name}");
                    rrf = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (nearest == null && recommend == null && discover == null && context == null && orderBy == null && fusion == null && rrf == null && dbsf == null && formula == null && sample == null && relevanceFeedback == null && text == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.DbsfQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.DbsfQuery> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.DbsfQuery).Name}");
                    dbsf = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (nearest == null && recommend == null && discover == null && context == null && orderBy == null && fusion == null && rrf == null && dbsf == null && formula == null && sample == null && relevanceFeedback == null && text == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.FormulaQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.FormulaQuery> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.FormulaQuery).Name}");
                    formula = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (nearest == null && recommend == null && discover == null && context == null && orderBy == null && fusion == null && rrf == null && dbsf == null && formula == null && sample == null && relevanceFeedback == null && text == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.SampleQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.SampleQuery> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.SampleQuery).Name}");
                    sample = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (nearest == null && recommend == null && discover == null && context == null && orderBy == null && fusion == null && rrf == null && dbsf == null && formula == null && sample == null && relevanceFeedback == null && text == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.RelevanceFeedbackQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.RelevanceFeedbackQuery> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.RelevanceFeedbackQuery).Name}");
                    relevanceFeedback = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (nearest == null && recommend == null && discover == null && context == null && orderBy == null && fusion == null && rrf == null && dbsf == null && formula == null && sample == null && relevanceFeedback == null && text == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.TextQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.TextQuery> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.TextQuery).Name}");
                    text = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            var __value = new global::Qdrant.Query(
                nearest,

                recommend,

                discover,

                context,

                orderBy,

                fusion,

                rrf,

                dbsf,

                formula,

                sample,

                relevanceFeedback,

                text
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Qdrant.Query value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsNearest)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.NearestQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.NearestQuery?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.NearestQuery).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickNearest(), typeInfo);
            }
            else if (value.IsRecommend)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.RecommendQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.RecommendQuery?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.RecommendQuery).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickRecommend(), typeInfo);
            }
            else if (value.IsDiscover)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.DiscoverQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.DiscoverQuery?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.DiscoverQuery).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickDiscover(), typeInfo);
            }
            else if (value.IsContext)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.ContextQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.ContextQuery?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.ContextQuery).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickContext(), typeInfo);
            }
            else if (value.IsOrderBy)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.OrderByQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.OrderByQuery?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.OrderByQuery).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOrderBy(), typeInfo);
            }
            else if (value.IsFusion)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.FusionQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.FusionQuery?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.FusionQuery).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickFusion(), typeInfo);
            }
            else if (value.IsRrf)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.RrfQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.RrfQuery?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.RrfQuery).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickRrf(), typeInfo);
            }
            else if (value.IsDbsf)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.DbsfQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.DbsfQuery?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.DbsfQuery).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickDbsf(), typeInfo);
            }
            else if (value.IsFormula)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.FormulaQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.FormulaQuery?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.FormulaQuery).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickFormula(), typeInfo);
            }
            else if (value.IsSample)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.SampleQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.SampleQuery?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.SampleQuery).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSample(), typeInfo);
            }
            else if (value.IsRelevanceFeedback)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.RelevanceFeedbackQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.RelevanceFeedbackQuery?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.RelevanceFeedbackQuery).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickRelevanceFeedback(), typeInfo);
            }
            else if (value.IsText)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qdrant.TextQuery), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qdrant.TextQuery?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qdrant.TextQuery).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickText(), typeInfo);
            }
        }
    }
}