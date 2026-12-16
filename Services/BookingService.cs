using Microsoft.EntityFrameworkCore;
using MiniHotel.Data;
using MiniHotel.Models;
namespace MiniHotel.Services;
public class BookingService {
 public void Save(int id,int roomId,int guestId,int tariffId,DateTime arrival,DateTime departure){
 using var db=new HotelDbContext(); using var tx=db.Database.BeginTransaction();
 var room=db.Rooms.Find(roomId)??throw new Exception("Номер не найден.");
 var tariff=db.Tariffs.Find(tariffId)??throw new Exception("Тариф не найден.");
 if(db.Guests.Find(guestId)==null||tariff.RoomCategoryId!=room.RoomCategoryId)throw new Exception("Проверьте гостя и категорию тарифа.");
 arrival=arrival.Date; departure=departure.Date;
 if(departure<=arrival)throw new Exception("Выезд должен быть позже заезда.");
 if(db.Bookings.Any(b=>b.Id!=id&&b.RoomId==roomId&&(b.Status=="Забронировано"||b.Status=="Заселён")&&b.Arrival<departure&&b.Departure>arrival))throw new Exception("Номер уже забронирован на эти даты.");
 var booking=id==0?new Booking():db.Bookings.Find(id)??throw new Exception("Бронь не найдена.");
 if(booking.Status!="Забронировано")throw new Exception("Изменять можно только активную бронь до заселения.");
 if(id==0||booking.TariffId!=tariffId)booking.DailyPrice=tariff.DailyPrice;
 booking.RoomId=roomId;booking.GuestId=guestId;booking.TariffId=tariffId;booking.Arrival=arrival;booking.Departure=departure;
 if(id==0)db.Bookings.Add(booking);db.SaveChanges();tx.Commit(); }
 public void Transition(int id,string action){using var db=new HotelDbContext();using var tx=db.Database.BeginTransaction();var b=db.Bookings.Find(id)??throw new Exception("Бронь не найдена.");var r=db.Rooms.Find(b.RoomId)??throw new Exception("Номер не найден.");
 switch(action){case "cancel" when b.Status=="Забронировано":b.Status="Отменено";break;
 case "in" when b.Status=="Забронировано":if(r.Status!="Свободно")throw new Exception("Заселение возможно только в свободный чистый номер.");if(DateTime.Today<b.Arrival.Date||DateTime.Today>=b.Departure.Date)throw new Exception("Сегодня вне периода бронирования.");b.Status="Заселён";r.Status="Занято";break;
 case "out" when b.Status=="Заселён":b.Status="Завершено";r.Status="Грязно";db.Cleanings.Add(new Cleaning{RoomId=r.Id,CreatedAt=DateTime.Now});break;
 default:throw new Exception("Недопустимое изменение статуса.");}db.SaveChanges();tx.Commit();}
}
