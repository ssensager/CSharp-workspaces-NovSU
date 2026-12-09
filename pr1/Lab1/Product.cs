public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; }
    public ProductCategory Category { get; set; }
    public string[] Tags { get; set; } = [];

    public Product? Parent { get; private set; }
    public List<Product> Children { get; } = [];

    public void AddChild(Product child)
    {
        child.Parent = this;
        Children.Add(child);
    }

    public override string ToString() =>
        $"ID: {Id}\nНазвание: {Name}\nЦена: {Price:F2}\nКоличество: {Quantity}\n" +
        $"Дата создания: {CreatedAt:dd.MM.yyyy}\nКатегория: {Category}\nТеги: {string.Join(", ", Tags)}";
}
