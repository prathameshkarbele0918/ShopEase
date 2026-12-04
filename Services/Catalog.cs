using ShopEase.Models;
namespace ShopEase.Services;
public class Catalog {
 public IReadOnlyList<Product> Products {get;} = new Product[] {
 new(1,"Studio Headphones","Electronics",2499,"🎧","Comfortable wireless listening."),new(2,"Everyday Backpack","Lifestyle",1299,"🎒","Lightweight and practical."),new(3,"Smart Watch","Electronics",3999,"⌚","Track your everyday activity."),new(4,"Ceramic Mug","Home",399,"☕","A simple desk companion."),new(5,"Desk Lamp","Home",999,"💡","Warm adjustable lighting."),new(6,"Travel Bottle","Lifestyle",599,"🧴","Reusable travel companion.")};
 public Product? Find(int id) => Products.FirstOrDefault(x=>x.Id==id);
}
