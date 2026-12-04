using Microsoft.JSInterop;
using ShopEase.Models;
namespace ShopEase.Services;
public class CartState(IJSRuntime js, Catalog catalog) {
 public Cart Cart {get; private set;} = new(); public bool Ready {get;private set;} public event Action? Changed;
 public int Count => Cart.Lines.Sum(x=>x.Quantity);
 public decimal Total => Cart.Lines.Sum(x=>(catalog.Find(x.ProductId)?.Price ?? 0)*x.Quantity);
 public async Task Load() { if(Ready) return; try { var rows=await js.InvokeAsync<List<CartLine>?>("shopCart.load"); foreach(var row in (rows ?? new()).Take(100)) if(catalog.Find(row.ProductId)!=null) Cart.Set(row.ProductId,row.Quantity); } catch(JSException) {} Ready=true; Changed?.Invoke(); }
 public async Task Set(int id,int quantity) { if(catalog.Find(id)==null) return; Cart.Set(id,quantity); await Save(); }
 public Task Add(int id) => Set(id,(Cart.Lines.FirstOrDefault(x=>x.ProductId==id)?.Quantity ?? 0)+1);
 public async Task Clear() {Cart.Lines.Clear(); await Save();}
 private async Task Save() { try {await js.InvokeVoidAsync("shopCart.save",Cart.Lines);} catch(JSException) {} Changed?.Invoke(); }
}
