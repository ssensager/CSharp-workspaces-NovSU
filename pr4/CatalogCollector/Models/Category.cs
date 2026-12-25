using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace CatalogCollector.Models;

[Index(nameof(Name), IsUnique = true)]
public class Category
{
    [JsonIgnore] // Служебный ключ БД — в JSON не выгружаем
    public int Id { get; set; }

    public string Name { get; set; } = "";
    public string Url { get; set; } = "";

    // Коллекция дочерних записей (одна категория -> много книг)
    public List<Book> Books { get; set; } = new();
}