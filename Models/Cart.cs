namespace ShopEase.Models;
public sealed record CartLine(int ProductId, int Quantity);
public sealed class Cart {
 public List<CartLine> Lines { get; set; } = new();
 public void Set(int id, int quantity) { Lines.RemoveAll(x => x.ProductId == id); if(quantity > 0) Lines.Add(new(id, Math.Min(quantity, 99))); }
}
