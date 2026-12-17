using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace MiniHotel.Data.Migrations;
[DbContext(typeof(HotelDbContext))]
[Migration("202612170001_Initial")]
public class Initial : Migration
{
 protected override void Up(MigrationBuilder m){
 m.Sql("""
CREATE TABLE RoomCategorys (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL);
CREATE UNIQUE INDEX IX_RoomCategorys_Name ON RoomCategorys(Name);
CREATE TABLE Guests (Id INTEGER PRIMARY KEY AUTOINCREMENT, FullName TEXT NOT NULL, Phone TEXT NOT NULL, PassportSeries TEXT NOT NULL, PassportNumber TEXT NOT NULL, IssueDate TEXT NOT NULL, IssuedBy TEXT NOT NULL);
CREATE TABLE ExtraServices (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Price INTEGER NOT NULL);
CREATE TABLE Rooms (Id INTEGER PRIMARY KEY AUTOINCREMENT, Number TEXT NOT NULL, RoomCategoryId INTEGER NOT NULL REFERENCES RoomCategorys(Id) ON DELETE RESTRICT, Status TEXT NOT NULL);
CREATE UNIQUE INDEX IX_Rooms_Number ON Rooms(Number);
CREATE INDEX IX_Rooms_RoomCategoryId ON Rooms(RoomCategoryId);
CREATE TABLE Tariffs (Id INTEGER PRIMARY KEY AUTOINCREMENT, RoomCategoryId INTEGER NOT NULL REFERENCES RoomCategorys(Id) ON DELETE RESTRICT, Name TEXT NOT NULL, DailyPrice INTEGER NOT NULL);
CREATE INDEX IX_Tariffs_RoomCategoryId ON Tariffs(RoomCategoryId);
CREATE TABLE Bookings (Id INTEGER PRIMARY KEY AUTOINCREMENT, RoomId INTEGER NOT NULL REFERENCES Rooms(Id) ON DELETE RESTRICT, GuestId INTEGER NOT NULL REFERENCES Guests(Id) ON DELETE RESTRICT, TariffId INTEGER NOT NULL REFERENCES Tariffs(Id) ON DELETE RESTRICT, Arrival TEXT NOT NULL, Departure TEXT NOT NULL, DailyPrice INTEGER NOT NULL, Status TEXT NOT NULL);
CREATE INDEX IX_Bookings_RoomId ON Bookings(RoomId);
CREATE INDEX IX_Bookings_GuestId ON Bookings(GuestId);
CREATE INDEX IX_Bookings_TariffId ON Bookings(TariffId);
CREATE TABLE Cleanings (Id INTEGER PRIMARY KEY AUTOINCREMENT, RoomId INTEGER NOT NULL REFERENCES Rooms(Id) ON DELETE RESTRICT, CreatedAt TEXT NOT NULL, CompletedAt TEXT NULL, Status TEXT NOT NULL);
CREATE INDEX IX_Cleanings_RoomId ON Cleanings(RoomId);
CREATE TABLE ServiceCharges (Id INTEGER PRIMARY KEY AUTOINCREMENT, BookingId INTEGER NOT NULL REFERENCES Bookings(Id) ON DELETE RESTRICT, ExtraServiceId INTEGER NOT NULL REFERENCES ExtraServices(Id) ON DELETE RESTRICT, Quantity INTEGER NOT NULL, UnitPrice INTEGER NOT NULL);
CREATE INDEX IX_ServiceCharges_BookingId ON ServiceCharges(BookingId);
CREATE INDEX IX_ServiceCharges_ExtraServiceId ON ServiceCharges(ExtraServiceId);
"""); }
 protected override void Down(MigrationBuilder m){foreach(var t in new[]{"ServiceCharges","Cleanings","Bookings","Tariffs","Rooms","ExtraServices","Guests","RoomCategorys"})m.DropTable(t);}
}
