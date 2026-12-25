using CatalogCollector.Models;
using Newtonsoft.Json;

namespace CatalogCollector.Serialization;

public class StarRatingJsonConverter : JsonConverter<StarRating>
{
    public override void WriteJson(JsonWriter writer, StarRating value, JsonSerializer serializer)
    {
        // В JSON рейтинг хранится одной читаемой строкой, например "★★★☆☆"
        writer.WriteValue(value.ToStars());
    }

    public override StarRating ReadJson(
        JsonReader reader,
        Type objectType,
        StarRating existingValue,
        bool hasExistingValue,
        JsonSerializer serializer)
    {
        if (reader.TokenType != JsonToken.String || reader.Value is not string text)
            throw new JsonSerializationException($"Ожидалась строка рейтинга (например, '★★★☆☆'), получено: {reader.Value ?? "null"}");

        try
        {
            return StarRating.ParseStars(text);
        }
        catch (Exception ex) when (ex is FormatException or ArgumentOutOfRangeException)
        {
            throw new JsonSerializationException($"Некорректный формат рейтинга в JSON: '{text}'", ex);
        }
    }
}