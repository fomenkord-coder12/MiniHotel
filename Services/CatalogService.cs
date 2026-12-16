using Microsoft.EntityFrameworkCore;
using MiniHotel.Data;
using MiniHotel.Models;
namespace MiniHotel.Services;
public class CatalogService {
 public List<T> Read<T>() where T:class {using var db=new HotelDbContext(); IQueryable<T> q=db.Set<T>().AsNoTracking(); if(typeof(T)==typeof(Room))q=q.Include("RoomCategory"); if(typeof(T)==typeof(Tariff))q=q.Include("RoomCategory"); return q.ToList();}
 public void Save<T>(T item,int id) where T:class {using var db=new HotelDbContext(); if(id==0)db.Add(item);else db.Update(item);db.SaveChanges();}
 public void Delete<T>(int id) where T:class {using var db=new HotelDbContext(); var item=db.Set<T>().Find(id); if(item!=null){db.Remove(item);db.SaveChanges();}}
}
