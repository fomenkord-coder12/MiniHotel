using MiniHotel.Data;
using Microsoft.EntityFrameworkCore;
namespace MiniHotel.Services;
public class CleaningService {
 public void Complete(int id){using var db=new HotelDbContext();using var tx=db.Database.BeginTransaction();var c=db.Cleanings.Find(id)??throw new Exception("Задание не найдено.");var r=db.Rooms.Find(c.RoomId)??throw new Exception("Номер не найден.");if(c.Status!="Ожидает"||r.Status!="Грязно")throw new Exception("Уборка уже завершена или номер недоступен.");c.Status="Завершено";c.CompletedAt=DateTime.Now;r.Status="Свободно";db.SaveChanges();tx.Commit();}
}
