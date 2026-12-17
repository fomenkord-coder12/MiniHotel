using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace MiniHotel.Data.Migrations;
[DbContext(typeof(HotelDbContext))]
public class HotelDbContextModelSnapshot : ModelSnapshot {
 protected override void BuildModel(ModelBuilder modelBuilder) {
  modelBuilder.HasAnnotation("ProductVersion", "8.0.11");
  modelBuilder.Entity("MiniHotel.Models.RoomCategory", b => {
   b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
   b.Property<string>("Name").IsRequired().HasColumnType("TEXT");
   b.HasKey("Id");
   b.HasIndex("Name").IsUnique();
   b.ToTable("RoomCategorys");
  });
  modelBuilder.Entity("MiniHotel.Models.Guest", b => {
   b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
   b.Property<string>("FullName").IsRequired().HasColumnType("TEXT");
   b.Property<string>("Phone").IsRequired().HasColumnType("TEXT");
   b.Property<string>("PassportSeries").IsRequired().HasColumnType("TEXT");
   b.Property<string>("PassportNumber").IsRequired().HasColumnType("TEXT");
   b.Property<DateTime>("IssueDate").HasColumnType("TEXT");
   b.Property<string>("IssuedBy").IsRequired().HasColumnType("TEXT");
   b.HasKey("Id");
   b.ToTable("Guests");
  });
  modelBuilder.Entity("MiniHotel.Models.ExtraService", b => {
   b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
   b.Property<string>("Name").IsRequired().HasColumnType("TEXT");
   b.Property<long>("Price").HasColumnType("INTEGER");
   b.HasKey("Id");
   b.ToTable("ExtraServices");
  });
  modelBuilder.Entity("MiniHotel.Models.Room", b => {
   b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
   b.Property<string>("Number").IsRequired().HasColumnType("TEXT");
   b.Property<int>("RoomCategoryId").HasColumnType("INTEGER");
   b.Property<string>("Status").IsRequired().HasColumnType("TEXT");
   b.HasKey("Id");
   b.HasIndex("RoomCategoryId");
   b.HasIndex("Number").IsUnique();
   b.ToTable("Rooms");
  });
  modelBuilder.Entity("MiniHotel.Models.Tariff", b => {
   b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
   b.Property<int>("RoomCategoryId").HasColumnType("INTEGER");
   b.Property<string>("Name").IsRequired().HasColumnType("TEXT");
   b.Property<long>("DailyPrice").HasColumnType("INTEGER");
   b.HasKey("Id");
   b.HasIndex("RoomCategoryId");
   b.ToTable("Tariffs");
  });
  modelBuilder.Entity("MiniHotel.Models.Booking", b => {
   b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
   b.Property<int>("RoomId").HasColumnType("INTEGER");
   b.Property<int>("GuestId").HasColumnType("INTEGER");
   b.Property<int>("TariffId").HasColumnType("INTEGER");
   b.Property<DateTime>("Arrival").HasColumnType("TEXT");
   b.Property<DateTime>("Departure").HasColumnType("TEXT");
   b.Property<long>("DailyPrice").HasColumnType("INTEGER");
   b.Property<string>("Status").IsRequired().HasColumnType("TEXT");
   b.HasKey("Id");
   b.HasIndex("RoomId");
   b.HasIndex("GuestId");
   b.HasIndex("TariffId");
   b.ToTable("Bookings");
  });
  modelBuilder.Entity("MiniHotel.Models.Cleaning", b => {
   b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
   b.Property<int>("RoomId").HasColumnType("INTEGER");
   b.Property<DateTime>("CreatedAt").HasColumnType("TEXT");
   b.Property<DateTime?>("CompletedAt").HasColumnType("TEXT");
   b.Property<string>("Status").IsRequired().HasColumnType("TEXT");
   b.HasKey("Id");
   b.HasIndex("RoomId");
   b.ToTable("Cleanings");
  });
  modelBuilder.Entity("MiniHotel.Models.ServiceCharge", b => {
   b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
   b.Property<int>("BookingId").HasColumnType("INTEGER");
   b.Property<int>("ExtraServiceId").HasColumnType("INTEGER");
   b.Property<int>("Quantity").HasColumnType("INTEGER");
   b.Property<long>("UnitPrice").HasColumnType("INTEGER");
   b.HasKey("Id");
   b.HasIndex("BookingId");
   b.HasIndex("ExtraServiceId");
   b.ToTable("ServiceCharges");
  });
  modelBuilder.Entity("MiniHotel.Models.Room", b => {
   b.HasOne("MiniHotel.Models.RoomCategory", "RoomCategory").WithMany().HasForeignKey("RoomCategoryId").OnDelete(DeleteBehavior.Restrict).IsRequired();
   b.Navigation("RoomCategory");
  });
  modelBuilder.Entity("MiniHotel.Models.Tariff", b => {
   b.HasOne("MiniHotel.Models.RoomCategory", "RoomCategory").WithMany().HasForeignKey("RoomCategoryId").OnDelete(DeleteBehavior.Restrict).IsRequired();
   b.Navigation("RoomCategory");
  });
  modelBuilder.Entity("MiniHotel.Models.Booking", b => {
   b.HasOne("MiniHotel.Models.Room", null).WithMany().HasForeignKey("RoomId").OnDelete(DeleteBehavior.Restrict).IsRequired();
   b.HasOne("MiniHotel.Models.Guest", null).WithMany().HasForeignKey("GuestId").OnDelete(DeleteBehavior.Restrict).IsRequired();
   b.HasOne("MiniHotel.Models.Tariff", null).WithMany().HasForeignKey("TariffId").OnDelete(DeleteBehavior.Restrict).IsRequired();
  });
  modelBuilder.Entity("MiniHotel.Models.Cleaning", b => {
   b.HasOne("MiniHotel.Models.Room", null).WithMany().HasForeignKey("RoomId").OnDelete(DeleteBehavior.Restrict).IsRequired();
  });
  modelBuilder.Entity("MiniHotel.Models.ServiceCharge", b => {
   b.HasOne("MiniHotel.Models.Booking", null).WithMany("Charges").HasForeignKey("BookingId").OnDelete(DeleteBehavior.Restrict).IsRequired();
   b.HasOne("MiniHotel.Models.ExtraService", null).WithMany().HasForeignKey("ExtraServiceId").OnDelete(DeleteBehavior.Restrict).IsRequired();
  });
  modelBuilder.Entity("MiniHotel.Models.Booking", b => b.Navigation("Charges"));
 }
}
