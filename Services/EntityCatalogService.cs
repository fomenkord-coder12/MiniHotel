namespace MiniHotel.Services;
public class EntityCatalogService<T> where T:class {
 private readonly CatalogService catalog=new();
 public List<T> Read()=>catalog.Read<T>();
 public void Save(T item,int id)=>catalog.Save(item,id);
 public void Delete(int id)=>catalog.Delete<T>(id);
}
