using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniHotel.Models;
using MiniHotel.Services;
using MiniHotel.Data;

// Только HotelDbContext (в пространстве имён MiniHotel.Data) использует
// этот класс вместо System.Environment. В обычном режиме путь не меняется.
namespace MiniHotel.Data
{
    internal static class Environment
    {
        [ThreadStatic] internal static string? Root;
        internal enum SpecialFolder { LocalApplicationData }
        internal static string GetFolderPath(SpecialFolder folder) =>
            Root ?? System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData);
    }
}

namespace MiniHotel.Tests
{
public static class Tests
{
    // Вызвать из окна Immediate в Visual Studio: MiniHotel.Tests.Tests.RunAll()
    public static string RunAll()
    {
        var report = new StringBuilder();
        int passed = 0, failed = 0;
        void Run(string name, Action action)
        {
            try { action(); passed++; report.AppendLine("[OK] " + name); }
            catch (Exception ex) { failed++; report.AppendLine("[FAIL] " + name + ": " + ex.Message); }
        }
        Run("01. Стоимость проживания без услуг", () => { var test = new ModelTests(); test.CalculateLodging(); });
        Run("02. Стоимость проживания с минибаром и завтраком", () => { var test = new ModelTests(); test.CalculateWithCharges(); });
        Run("03. Точный расчёт денежных значений с копейками", () => { var test = new ModelTests(); test.CalculateKopecks(); });
        Run("04. Новая комната свободна, категория отображается", () => { var test = new ModelTests(); test.RoomDefaults(); });
        Run("05. Навигация меняет текущий раздел", () => { var test = new ModelTests(); test.Navigation(); });
        Run("06. Первая миграция и демонстрационные данные", () => { using var test = new CatalogTests(); test.InitialData(); });
        Run("07. Повторный запуск не дублирует данные", () => { using var test = new CatalogTests(); test.InitializationIsRepeatable(); });
        Run("08. Добавление номера и загрузка связанной категории", () => { using var test = new CatalogTests(); test.AddRoom(); });
        Run("09. Изменение номера сохраняется в базе", () => { using var test = new CatalogTests(); test.EditRoom(); });
        Run("10. Дубликат номера запрещён уникальным индексом", () => { using var test = new CatalogTests(); test.DuplicateRoomRejected(); });
        Run("11. Категорию со связанными номерами нельзя удалить", () => { using var test = new CatalogTests(); test.LinkedCategoryCannotBeDeleted(); });
        Run("12. Карточка гостя сохраняется и редактируется", () => { using var test = new CatalogTests(); test.SaveAndEditGuest(); });
        Run("13. Несвязанного гостя можно удалить", () => { using var test = new CatalogTests(); test.DeleteUnlinkedGuest(); });
        Run("14. Изменение тарифа сохраняется в SQLite", () => { using var test = new CatalogTests(); test.EditTariff(); });
        Run("15. Цена тарифа хранится как целое количество копеек", () => { using var test = new CatalogTests(); test.MoneyStoredAsInteger(); });
        Run("16. Создание брони со стоимостью и статусом", () => { using var test = new BookingTests(); test.CreateBookingSuccessfully(); });
        Run("17. Выезд не может быть раньше заезда или в тот же день", () => { using var test = new BookingTests(); test.InvalidDatesRejected(); });
        Run("18. Тариф другой категории не допускается", () => { using var test = new BookingTests(); test.WrongCategoryRejected(); });
        Run("19. Бронь без существующего гостя запрещена", () => { using var test = new BookingTests(); test.NonexistentGuestRejected(); });
        Run("20. Пересекающиеся бронирования запрещены", () => { using var test = new BookingTests(); test.OverlappingBookingRejected(); });
        Run("21. Соседние периоды без пересечения разрешены", () => { using var test = new BookingTests(); test.AdjacentBookingAllowed(); });
        Run("22. Отмена брони освобождает даты", () => { using var test = new BookingTests(); test.CancellationReleasesDates(); });
        Run("23. Редактирование собственной брони не конфликтует с ней", () => { using var test = new BookingTests(); test.EditBooking(); });
        Run("24. Цена старой брони не меняется вместе с тарифом", () => { using var test = new BookingTests(); test.BookingPriceSnapshot(); });
        Run("25. Заселение изменяет статус брони и номера", () => { using var test = new BookingTests(); test.CheckIn(); });
        Run("26. Заселение в грязный номер запрещено", () => { using var test = new BookingTests(); test.DirtyRoomRejected(); });
        Run("27. Заселение за пределами периода запрещено", () => { using var test = new BookingTests(); test.CheckInOutsideDatesRejected(); });
        Run("28. Выселение создаёт уборку, завершение освобождает номер", () => { using var test = new BookingTests(); test.CheckoutAndCleaning(); });
        Run("29. Выселить незаселённого гостя нельзя", () => { using var test = new BookingTests(); test.InvalidTransitionRejected(); });
        Run("30. Начисление минибара учитывает количество и фиксирует цену", () => { using var test = new ChargeTests(); test.ChargeAndPriceSnapshot(); });
        Run("31. Нулевое и отрицательное количество услуг запрещено", () => { using var test = new ChargeTests(); test.InvalidQuantityRejected(); });
        Run("32. Начисления разрешены только после заселения", () => { using var test = new ChargeTests(); test.ChargeBeforeCheckInRejected(); });
        Run("33. Связанную услугу нельзя удалить из справочника", () => { using var test = new ChargeTests(); test.LinkedServiceCannotBeDeleted(); });
        Run("34. Удаление ошибочного начисления пересчитывает итог", () => { using var test = new ChargeTests(); test.DeleteCharge(); });
        report.AppendLine($"Всего: {passed + failed}; пройдено: {passed}; ошибок: {failed}");
        string result = report.ToString();
        string path = Path.Combine(Path.GetTempPath(), "MiniHotel-TestResults.txt");
        File.WriteAllText(path, result, Encoding.UTF8);
        System.Diagnostics.Debug.WriteLine(result);
        return result;
    }
}

// Простые проверки
internal static class Check
{
    public static void True(bool value) { if (!value) throw new Exception("Ожидалось true."); }
    public static void False(bool value) => True(!value);
    public static void Equal<T>(T expected, T actual)
    { if (!EqualityComparer<T>.Default.Equals(expected, actual)) throw new Exception($"Ожидалось: {expected}; получено: {actual}"); }
    public static void NotEqual<T>(T expected, T actual)
    { if (EqualityComparer<T>.Default.Equals(expected, actual)) throw new Exception("Значения не должны совпадать."); }
    public static T Single<T>(IEnumerable<T> values) => values.Single();
    public static void Empty<T>(IEnumerable<T> values) => True(!values.Any());
    public static void NotNull(object? value) => True(value != null);
    public static void Contains(string expected, string actual) => True(actual.Contains(expected));
    public static void Contains<T>(IEnumerable<T> values, Func<T, bool> predicate) => True(values.Any(predicate));
    public static T Throws<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T ex) { return ex; }
        throw new Exception("Ожидалось исключение " + typeof(T).Name);
    }
}

public abstract class DatabaseTest : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "MiniHotel.Tests", Guid.NewGuid().ToString("N"));

    protected DatabaseTest()
    {
        if (MiniHotel.Data.Environment.Root != null)
            throw new InvalidOperationException("Параллельное использование тестовой БД запрещено.");
        MiniHotel.Data.Environment.Root = root;
        try
        {
            using var db = new MiniHotel.Data.HotelDbContext();
            db.Initialize();
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    protected string DatabasePath => Path.Combine(root, "MiniHotel", "hotel.db");

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        MiniHotel.Data.Environment.Root = null;
        if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
    }
}

public class ModelTests
{
    // 01. Стоимость проживания без услуг
    public void CalculateLodging()
    {
        var b = new Booking { Arrival = new(2026, 12, 1), Departure = new(2026, 12, 4), DailyPrice = 2500m };
        Check.Equal(7500m, b.CalculateTotal());
    }

    // 02. Стоимость проживания с минибаром и завтраком
    public void CalculateWithCharges()
    {
        var b = new Booking { Arrival = new(2026, 12, 1), Departure = new(2026, 12, 3), DailyPrice = 2500m,
            Charges = new() {
                new() { Quantity = 2, UnitPrice = 100m },
                new() { Quantity = 1, UnitPrice = 180m },
                new() { Quantity = 1, UnitPrice = 600m }
            }
        };
        Check.Equal(5980m, b.CalculateTotal());
    }

    // 03. Точный расчёт денежных значений с копейками
    public void CalculateKopecks()
    {
        var b = new Booking { Arrival = new(2026, 12, 1), Departure = new(2026, 12, 3), DailyPrice = 2500.55m,
            Charges = new() { new() { Quantity = 3, UnitPrice = 10.01m } }
        };
        Check.Equal(5031.13m, b.CalculateTotal());
    }

    // 04. Новая комната свободна, категория отображается
    public void RoomDefaults()
    {
        var room = new Room { RoomCategory = new RoomCategory { Name = "Люкс" } };
        Check.Equal("Свободно", room.Status);
        Check.Equal("Люкс", room.Category);
    }

    // 05. Навигация меняет текущий раздел
    public void Navigation()
    {
        var navigation = new NavigationService();
        Check.Equal("Шахматка", navigation.CurrentPage);
        navigation.Navigate("Бронирования");
        Check.Equal("Бронирования", navigation.CurrentPage);
    }
}

public class CatalogTests : DatabaseTest
{
    // 06. Первая миграция и демонстрационные данные
    public void InitialData()
    {
        using var db = new HotelDbContext();
        Check.True(File.Exists(DatabasePath));
        Check.Single(db.Database.GetAppliedMigrations());
        Check.Equal(12, db.Rooms.Count());
        Check.Equal(3, db.RoomCategorys.Count());
        Check.Equal(3, db.Tariffs.Count());
        Check.Equal(3, db.ExtraServices.Count());
        Check.Single(db.Guests);
    }

    // 07. Повторный запуск не дублирует данные
    public void InitializationIsRepeatable()
    {
        using var db = new HotelDbContext();
        db.Initialize();
        Check.Equal(12, db.Rooms.Count());
        Check.Single(db.Guests);
        Check.Equal(3, db.ExtraServices.Count());
    }

    // 08. Добавление номера и загрузка связанной категории
    public void AddRoom()
    {
        using var db = new HotelDbContext();
        int categoryId = db.RoomCategorys.First().Id;
        var service = new RoomService();
        var room = new Room { Number = "999", RoomCategoryId = categoryId };
        service.Save(room, 0);
        var saved = Check.Single(service.Read().Where(r => r.Number == "999"));
        Check.Equal(categoryId, saved.RoomCategoryId);
        Check.False(string.IsNullOrWhiteSpace(saved.Category));
    }

    // 09. Изменение номера сохраняется в базе
    public void EditRoom()
    {
        var service = new RoomService();
        var existing = service.Read().First();
        var changed = new Room { Id = existing.Id, Number = "888", RoomCategoryId = existing.RoomCategoryId, Status = existing.Status };
        service.Save(changed, changed.Id);
        Check.Equal("888", service.Read().Single(r => r.Id == changed.Id).Number);
    }

    // 10. Дубликат номера запрещён уникальным индексом
    public void DuplicateRoomRejected()
    {
        var service = new RoomService();
        var existing = service.Read().First();
        Check.Throws<DbUpdateException>(() => service.Save(new Room { Number = existing.Number, RoomCategoryId = existing.RoomCategoryId }, 0));
        Check.Equal(12, service.Read().Count);
    }

    // 11. Категорию со связанными номерами нельзя удалить
    public void LinkedCategoryCannotBeDeleted()
    {
        var catalog = new CatalogService();
        int id = catalog.Read<RoomCategory>().First().Id;
        Check.Throws<DbUpdateException>(() => catalog.Delete<RoomCategory>(id));
        Check.Contains(catalog.Read<RoomCategory>(), c => c.Id == id);
    }

    // 12. Карточка гостя сохраняется и редактируется
    public void SaveAndEditGuest()
    {
        var service = new GuestService();
        var guest = new Guest { FullName = "Тестовый Гость", Phone = "+70000000001", PassportSeries = "0000",
            PassportNumber = "123456", IssuedBy = "Демо", IssueDate = new(2020, 1, 1) };
        service.Save(guest, 0);
        guest.Phone = "+70000000002";
        service.Save(guest, guest.Id);
        var saved = service.Read().Single(g => g.Id == guest.Id);
        Check.Equal("+70000000002", saved.Phone);
        Check.Equal("123456", saved.PassportNumber);
        Check.Equal(new DateTime(2020, 1, 1), saved.IssueDate);
    }

    // 13. Несвязанного гостя можно удалить
    public void DeleteUnlinkedGuest()
    {
        var service = new GuestService();
        int id = service.Read().Single().Id;
        service.Delete(id);
        Check.Empty(service.Read());
    }

    // 14. Изменение тарифа сохраняется в SQLite
    public void EditTariff()
    {
        var service = new TariffService();
        var existing = service.Read().First();
        var changed = new Tariff { Id = existing.Id, Name = existing.Name, RoomCategoryId = existing.RoomCategoryId, DailyPrice = 3210.55m };
        service.Save(changed, changed.Id);
        Check.Equal(3210.55m, service.Read().Single(t => t.Id == changed.Id).DailyPrice);
    }

    // 15. Цена тарифа хранится как целое количество копеек
    public void MoneyStoredAsInteger()
    {
        using var db = new HotelDbContext();
        var tariff = db.Tariffs.First();
        tariff.DailyPrice = 2500.55m;
        db.SaveChanges();
        using var connection = new SqliteConnection($"Data Source={DatabasePath};Mode=ReadOnly");
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT DailyPrice, typeof(DailyPrice) FROM Tariffs WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", tariff.Id);
        using var reader = cmd.ExecuteReader();
        Check.True(reader.Read());
        Check.Equal(250055L, reader.GetInt64(0));
        Check.Equal("integer", reader.GetString(1));
    }
}

public abstract class BookingDatabaseTest : DatabaseTest
{
    protected readonly BookingService BookingService = new();
    protected DateTime Today => DateTime.Today;

    protected (int Room, int Guest, int Tariff) Ids()
    {
        using var db = new HotelDbContext();
        var room = db.Rooms.OrderBy(r => r.Id).First();
        return (room.Id, db.Guests.First().Id, db.Tariffs.First(t => t.RoomCategoryId == room.RoomCategoryId).Id);
    }

    protected int CreateBooking(DateTime? arrival = null, DateTime? departure = null)
    {
        var ids = Ids();
        BookingService.Save(0, ids.Room, ids.Guest, ids.Tariff, arrival ?? Today, departure ?? Today.AddDays(2));
        using var db = new HotelDbContext();
        return db.Bookings.OrderByDescending(b => b.Id).First().Id;
    }

    protected Booking ReadBooking(int id)
    {
        using var db = new HotelDbContext();
        return db.Bookings.AsNoTracking().Include(b => b.Charges).Single(b => b.Id == id);
    }

    protected Room ReadRoom(int id)
    {
        using var db = new HotelDbContext();
        return db.Rooms.AsNoTracking().Single(r => r.Id == id);
    }
}

public class BookingTests : BookingDatabaseTest
{
    // 16. Создание брони со стоимостью и статусом
    public void CreateBookingSuccessfully()
    {
        var booking = ReadBooking(CreateBooking());
        Check.Equal("Забронировано", booking.Status);
        Check.Equal(5000m, booking.CalculateTotal());
        Check.Equal(Ids().Guest, booking.GuestId);
    }

    // 17. Выезд не может быть раньше заезда или в тот же день
    public void InvalidDatesRejected()
    {
        var ids = Ids();
        foreach (var departure in new[] { Today, Today.AddDays(-1) })
        {
            var ex = Check.Throws<Exception>(() => BookingService.Save(0, ids.Room, ids.Guest, ids.Tariff, Today, departure));
            Check.Contains("Выезд должен быть позже заезда", ex.Message);
        }
        using var db = new HotelDbContext();
        Check.Empty(db.Bookings);
    }

    // 18. Тариф другой категории не допускается
    public void WrongCategoryRejected()
    {
        var ids = Ids();
        using var db = new HotelDbContext();
        var different = db.Tariffs.First(t => t.Id != ids.Tariff);
        var ex = Check.Throws<Exception>(() => BookingService.Save(0, ids.Room, ids.Guest, different.Id, Today, Today.AddDays(2)));
        Check.Contains("категорию тарифа", ex.Message);
        Check.Empty(db.Bookings);
    }

    // 19. Бронь без существующего гостя запрещена
    public void NonexistentGuestRejected()
    {
        var ids = Ids();
        var ex = Check.Throws<Exception>(() => BookingService.Save(0, ids.Room, -1, ids.Tariff, Today, Today.AddDays(2)));
        Check.Contains("Проверьте гостя", ex.Message);
    }

    // 20. Пересекающиеся бронирования запрещены
    public void OverlappingBookingRejected()
    {
        CreateBooking();
        var ex = Check.Throws<Exception>(() => CreateBooking(Today.AddDays(1), Today.AddDays(3)));
        Check.Contains("уже забронирован", ex.Message);
        using var db = new HotelDbContext();
        Check.Single(db.Bookings);
    }

    // 21. Соседние периоды без пересечения разрешены
    public void AdjacentBookingAllowed()
    {
        CreateBooking();
        CreateBooking(Today.AddDays(2), Today.AddDays(4));
        using var db = new HotelDbContext();
        Check.Equal(2, db.Bookings.Count());
    }

    // 22. Отмена брони освобождает даты
    public void CancellationReleasesDates()
    {
        int id = CreateBooking();
        BookingService.Transition(id, "cancel");
        Check.Equal("Отменено", ReadBooking(id).Status);
        Check.NotEqual(id, CreateBooking());
    }

    // 23. Редактирование собственной брони не конфликтует с ней
    public void EditBooking()
    {
        int id = CreateBooking();
        var ids = Ids();
        BookingService.Save(id, ids.Room, ids.Guest, ids.Tariff, Today, Today.AddDays(3));
        Check.Equal(Today.AddDays(3), ReadBooking(id).Departure);
    }

    // 24. Цена старой брони не меняется вместе с тарифом
    public void BookingPriceSnapshot()
    {
        int id = CreateBooking();
        using (var db = new HotelDbContext())
        {
            var tariff = db.Tariffs.Find(Ids().Tariff)!;
            tariff.DailyPrice = 9999m;
            db.SaveChanges();
        }
        var ids = Ids();
        BookingService.Save(id, ids.Room, ids.Guest, ids.Tariff, Today, Today.AddDays(2));
        Check.Equal(2500m, ReadBooking(id).DailyPrice);
    }

    // 25. Заселение изменяет статус брони и номера
    public void CheckIn()
    {
        int id = CreateBooking();
        BookingService.Transition(id, "in");
        Check.Equal("Заселён", ReadBooking(id).Status);
        Check.Equal("Занято", ReadRoom(Ids().Room).Status);
    }

    // 26. Заселение в грязный номер запрещено
    public void DirtyRoomRejected()
    {
        int id = CreateBooking();
        using (var db = new HotelDbContext())
        {
            db.Rooms.Find(Ids().Room)!.Status = "Грязно";
            db.SaveChanges();
        }
        var ex = Check.Throws<Exception>(() => BookingService.Transition(id, "in"));
        Check.Contains("свободный чистый номер", ex.Message);
        Check.Equal("Забронировано", ReadBooking(id).Status);
        Check.Equal("Грязно", ReadRoom(Ids().Room).Status);
    }

    // 27. Заселение за пределами периода запрещено
    public void CheckInOutsideDatesRejected()
    {
        int id = CreateBooking(Today.AddDays(1), Today.AddDays(3));
        var ex = Check.Throws<Exception>(() => BookingService.Transition(id, "in"));
        Check.Contains("вне периода", ex.Message);
        Check.Equal("Свободно", ReadRoom(Ids().Room).Status);
    }

    // 28. Выселение создаёт уборку, завершение освобождает номер
    public void CheckoutAndCleaning()
    {
        int id = CreateBooking();
        BookingService.Transition(id, "in");
        BookingService.Transition(id, "out");
        Check.Equal("Завершено", ReadBooking(id).Status);
        Check.Equal("Грязно", ReadRoom(Ids().Room).Status);
        int cleaningId;
        using (var db = new HotelDbContext())
        {
            var c = Check.Single(db.Cleanings);
            Check.Equal(Ids().Room, c.RoomId);
            Check.Equal("Ожидает", c.Status);
            cleaningId = c.Id;
        }
        new CleaningService().Complete(cleaningId);
        Check.Equal("Свободно", ReadRoom(Ids().Room).Status);
        using var check = new HotelDbContext();
        var completed = check.Cleanings.Find(cleaningId)!;
        Check.Equal("Завершено", completed.Status);
        Check.NotNull(completed.CompletedAt);
    }

    // 29. Выселить незаселённого гостя нельзя
    public void InvalidTransitionRejected()
    {
        int id = CreateBooking();
        var ex = Check.Throws<Exception>(() => BookingService.Transition(id, "out"));
        Check.Contains("Недопустимое изменение статуса", ex.Message);
        Check.Equal("Забронировано", ReadBooking(id).Status);
        using var db = new HotelDbContext();
        Check.Empty(db.Cleanings);
    }
}

public class ChargeTests : BookingDatabaseTest
{
    private readonly ExtraServiceService services = new();

    private int WaterId() => services.Read().Single(s => s.Name == "Минибар — вода").Id;

    private int CheckedInBooking()
    {
        int id = CreateBooking();
        BookingService.Transition(id, "in");
        return id;
    }

    // 30. Начисление минибара учитывает количество и фиксирует цену
    public void ChargeAndPriceSnapshot()
    {
        int id = CheckedInBooking();
        int serviceId = WaterId();
        services.AddCharge(id, serviceId, 2);
        var c = Check.Single(ReadBooking(id).Charges);
        Check.Equal(2, c.Quantity);
        Check.Equal(100m, c.UnitPrice);
        Check.Equal(5200m, ReadBooking(id).CalculateTotal());
        var item = services.Read().Single(s => s.Id == serviceId);
        item.Price = 150m;
        services.Save(item, item.Id);
        Check.Equal(5200m, ReadBooking(id).CalculateTotal());
    }

    // 31. Нулевое и отрицательное количество услуг запрещено
    public void InvalidQuantityRejected()
    {
        int id = CheckedInBooking();
        foreach (int quantity in new[] { 0, -1, 100001 })
        {
            Check.Contains("положительное количество", Check.Throws<Exception>(() => services.AddCharge(id, WaterId(), quantity)).Message);
        }
        Check.Empty(ReadBooking(id).Charges);
    }

    // 32. Начисления разрешены только после заселения
    public void ChargeBeforeCheckInRejected()
    {
        int id = CreateBooking();
        Check.Contains("только при проживании", Check.Throws<Exception>(() => services.AddCharge(id, WaterId(), 1)).Message);
        Check.Empty(ReadBooking(id).Charges);
    }

    // 33. Связанную услугу нельзя удалить из справочника
    public void LinkedServiceCannotBeDeleted()
    {
        int id = CheckedInBooking();
        int serviceId = WaterId();
        services.AddCharge(id, serviceId, 1);
        Check.Throws<DbUpdateException>(() => services.Delete(serviceId));
        Check.Single(ReadBooking(id).Charges);
        Check.Contains(services.Read(), s => s.Id == serviceId);
    }

    // 34. Удаление ошибочного начисления пересчитывает итог
    public void DeleteCharge()
    {
        int id = CheckedInBooking();
        services.AddCharge(id, WaterId(), 2);
        int chargeId = Check.Single(ReadBooking(id).Charges).Id;
        services.RemoveCharge(id, chargeId);
        Check.Empty(ReadBooking(id).Charges);
        Check.Equal(5000m, ReadBooking(id).CalculateTotal());
    }
}

}
