using Microsoft.EntityFrameworkCore;
using MiniHotel.Data;
using MiniHotel.Models;
namespace MiniHotel.Services;
public class ExtraServiceService : EntityCatalogService<ExtraService> {
 public void AddCharge(int bookingId,int serviceId,int quantity){
  using var db=new HotelDbContext(); using var tx=db.Database.BeginTransaction();
  var booking=db.Bookings.Find(bookingId)??throw new Exception("Бронирование не найдено.");
  if(booking.Status!="Заселён")throw new Exception("Начисления доступны только при проживании.");
  var service=db.ExtraServices.Find(serviceId)??throw new Exception("Услуга не найдена.");
  if(quantity<=0||quantity>100000)throw new Exception("Введите положительное количество до 100000.");
  db.ServiceCharges.Add(new ServiceCharge{BookingId=bookingId,ExtraServiceId=serviceId,Quantity=quantity,UnitPrice=service.Price});db.SaveChanges();tx.Commit();
 }
 public void RemoveCharge(int bookingId,int chargeId){using var db=new HotelDbContext();var b=db.Bookings.Find(bookingId);if(b?.Status!="Заселён")throw new Exception("Изменение начислений доступно только при проживании.");var c=db.ServiceCharges.Find(chargeId);if(c==null||c.BookingId!=bookingId)throw new Exception("Начисление не найдено.");db.Remove(c);db.SaveChanges();}
}
