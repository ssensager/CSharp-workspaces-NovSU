using CatalogCollector.Serialization;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace CatalogCollector.Models;

[Index(nameof(Url), IsUnique = true)]
public class Book
{
    [JsonIgnore] // Служебный ключ БД — в JSON не выгружаем
    public int Id { get; set; }

    public string Title { get; set; } = "";
    public string Url { get; set; } = "";
    public double Price { get; set; }

    [JsonConverter(typeof(StarRatingJsonConverter))] // Подключаем собственный конвертер
    public StarRating Rating { get; set; }

    public bool InStock { get; set; }
    public string ImageUrl { get; set; } = "";

    [JsonIgnore] // Внешний ключ — в JSON не нужен
    public int CategoryId { get; set; }

    [JsonIgnore] // Обратная ссылка — убираем, чтобы не было циклов при сериализации
    public Category Category { get; set; } = null!;
}