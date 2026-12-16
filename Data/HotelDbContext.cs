using Microsoft.EntityFrameworkCore;
using MiniHotel.Models;
using System.IO;
namespace MiniHotel.Data;
public class HotelDbContext : DbContext {
 public DbSet<RoomCategory> RoomCategorys => Set<RoomCategory>(); public DbSet<Room> Rooms=>Set<Room>(); public DbSet<Guest> Guests=>Set<Guest>(); public DbSet<Tariff> Tariffs=>Set<Tariff>(); public DbSet<Booking> Bookings=>Set<Booking>(); public DbSet<Cleaning> Cleanings=>Set<Cleaning>(); public DbSet<ExtraService> ExtraServices=>Set<ExtraService>(); public DbSet<ServiceCharge> ServiceCharges=>Set<ServiceCharge>();
 protected override void OnConfiguring(DbContextOptionsBuilder b){var folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MiniHotel"); Directory.CreateDirectory(folder); b.UseSqlite($"Data Source={Path.Combine(folder,"hotel.db")};Foreign Keys=True");}
 protected override void OnModelCreating(ModelBuilder b){
 b.Entity<Room>().HasIndex(x=>x.Number).IsUnique(); b.Entity<RoomCategory>().HasIndex(x=>x.Name).IsUnique();
 b.Entity<Booking>().HasOne<Room>().WithMany().HasForeignKey(x=>x.RoomId); b.Entity<Booking>().HasOne<Guest>().WithMany().HasForeignKey(x=>x.GuestId); b.Entity<Booking>().HasOne<Tariff>().WithMany().HasForeignKey(x=>x.TariffId); b.Entity<Cleaning>().HasOne<Room>().WithMany().HasForeignKey(x=>x.RoomId); b.Entity<ServiceCharge>().HasOne<ExtraService>().WithMany().HasForeignKey(x=>x.ExtraServiceId);
 foreach(var fk in b.Model.GetEntityTypes().SelectMany(t=>t.GetForeignKeys())) fk.DeleteBehavior=DeleteBehavior.Restrict;
 b.Entity<Tariff>().Property(x=>x.DailyPrice).HasConversion(v=>decimal.ToInt64(v*100),v=>v/100m); b.Entity<Booking>().Property(x=>x.DailyPrice).HasConversion(v=>decimal.ToInt64(v*100),v=>v/100m); b.Entity<ExtraService>().Property(x=>x.Price).HasConversion(v=>decimal.ToInt64(v*100),v=>v/100m); b.Entity<ServiceCharge>().Property(x=>x.UnitPrice).HasConversion(v=>decimal.ToInt64(v*100),v=>v/100m);
 }
 public void Initialize(){ if(!Database.EnsureCreated())return; using var tx=Database.BeginTransaction(); var cats=new[]{"Стандарт","Комфорт","Люкс"}.Select(n=>new RoomCategory{Name=n}).ToArray(); RoomCategorys.AddRange(cats); SaveChanges(); for(int i=0;i<12;i++)Rooms.Add(new Room{Number=(i<6?101+i:201+i-6).ToString(),RoomCategoryId=cats[i/4].Id}); for(int i=0;i<3;i++)Tariffs.Add(new Tariff{Name="Базовый",RoomCategoryId=cats[i].Id,DailyPrice=2500+i*1500}); Guests.Add(new Guest{FullName="Иванов Иван Иванович (демо)",Phone="+70000000000",PassportSeries="0000",PassportNumber="000001",IssueDate=new DateTime(2020,1,1),IssuedBy="Демонстрационные данные"}); SaveChanges(); tx.Commit(); }
}
