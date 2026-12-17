using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniHotel.Models;
using MiniHotel.Services;
using MiniHotel.Data;
using System.Windows;
namespace MiniHotel.ViewModels;
public partial class MainViewModel : ObservableObject {
 private readonly NavigationService navigation=new(); private readonly CatalogService catalog=new();
 public string[] Pages {get;}=["Шахматка","Номера и категории","Гости","Бронирования","Уборка","Тарифы","Доп. услуги"];
 [ObservableProperty] private string currentPage="Шахматка";
 [ObservableProperty] private Room? selectedRoom;
 [ObservableProperty] private List<Room> rooms=new();
 [ObservableProperty] private List<RoomCategory> categories=new();
 [ObservableProperty] private List<Guest> guests=new();
 [ObservableProperty] private List<Tariff> tariffs=new();
 [ObservableProperty] private string search="";
 [ObservableProperty] private RoomCategory? selectedCategory;
 [ObservableProperty] private Guest? selectedGuest;
 [ObservableProperty] private Tariff? selectedTariff;
 public int FreeCount=>Rooms.Count(r=>r.Status=="Свободно"); public int OccupiedCount=>Rooms.Count(r=>r.Status=="Занято"); public int DirtyCount=>Rooms.Count(r=>r.Status=="Грязно");
 public MainViewModel(){Run(()=>{using var db=new HotelDbContext();db.Initialize();Refresh();});}
 private void Run(Action action){try{action();}catch(Exception e){MessageBox.Show(e.GetBaseException().Message,"Ошибка",MessageBoxButton.OK,MessageBoxImage.Warning);}}
 private void Refresh(){RefreshOperations();ExtraServices=catalog.Read<ExtraService>();Rooms=catalog.Read<Room>().OrderBy(x=>x.Number).ToList(); Categories=catalog.Read<RoomCategory>(); Tariffs=catalog.Read<Tariff>(); Filter(); OnPropertyChanged(nameof(FreeCount));OnPropertyChanged(nameof(OccupiedCount));OnPropertyChanged(nameof(DirtyCount));}
 private void Filter(){Guests=catalog.Read<Guest>().Where(x=>x.FullName.Contains(Search,StringComparison.OrdinalIgnoreCase)||x.Phone.Contains(Search)).ToList();}
 partial void OnSearchChanged(string value)=>Run(Filter);
 [RelayCommand] private void Navigate(string page){navigation.Navigate(page);CurrentPage=navigation.CurrentPage;SelectedRoom=null;}
 [RelayCommand] private void SelectRoom(Room room)=>SelectedRoom=room;
 private void Edit(string kind,bool existing){Run(()=>{var editor=new Views.CatalogEditor(kind,existing?(object?) (kind switch{"room"=>(object?)SelectedRoom,"category"=>SelectedCategory,"guest"=>SelectedGuest,"tariff"=>SelectedTariff,"service"=>SelectedExtraService,_=>null}):null,Categories); if(existing&&!editor.HasExisting){MessageBox.Show("Выберите запись.");return;} editor.Owner=Application.Current.MainWindow; if(editor.ShowDialog()==true){Refresh();}});}
 [RelayCommand] private void Add(string kind)=>Edit(kind,false);
 [RelayCommand] private void Change(string kind)=>Edit(kind,true);
 [RelayCommand] private void Remove(string kind){Run(()=>{if(MessageBox.Show("Удалить выбранную запись?","Подтверждение",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;switch(kind){case "service" when SelectedExtraService!=null:catalog.Delete<ExtraService>(SelectedExtraService.Id);break;case "room" when SelectedRoom!=null:catalog.Delete<Room>(SelectedRoom.Id);break;case "category" when SelectedCategory!=null:catalog.Delete<RoomCategory>(SelectedCategory.Id);break;case "guest" when SelectedGuest!=null:catalog.Delete<Guest>(SelectedGuest.Id);break;case "tariff" when SelectedTariff!=null:catalog.Delete<Tariff>(SelectedTariff.Id);break;default:MessageBox.Show("Выберите запись.");break;}Refresh();});}
 [ObservableProperty] private List<BookingRow> bookings=new();
 private List<BookingRow> allBookings=new();
 public string[] BookingStatuses {get;}=["Все статусы","Забронировано","Заселён","Завершено","Отменено"];
 [ObservableProperty] private string bookingFilter="Все статусы";
 partial void OnBookingFilterChanged(string value)=>ApplyBookingFilter();
 private void ApplyBookingFilter(){SelectedBooking=null;Bookings=allBookings.Where(x=>BookingFilter=="Все статусы"||x.Status==BookingFilter).ToList();}
 [ObservableProperty] private List<CleaningRow> cleanings=new();
 [ObservableProperty] private BookingRow? selectedBooking;
 [ObservableProperty] private CleaningRow? selectedCleaning;
 public record BookingRow(Booking Item,string Room,string Guest,string Tariff){public DateTime Arrival=>Item.Arrival;public DateTime Departure=>Item.Departure;public string Status=>Item.Status;public decimal Total=>Item.CalculateTotal();}
 public record CleaningRow(Cleaning Item,string Room){public DateTime CreatedAt=>Item.CreatedAt;public DateTime? CompletedAt=>Item.CompletedAt;public string Status=>Item.Status;}
 private void RefreshOperations(){using var db=new HotelDbContext();var rooms=db.Rooms.ToDictionary(x=>x.Id,x=>x.Number);var guests=db.Guests.ToDictionary(x=>x.Id,x=>x.FullName);var tariffs=db.Tariffs.ToDictionary(x=>x.Id,x=>x.Name);allBookings=db.Bookings.AsNoTracking().Include(x=>x.Charges).ToList().OrderByDescending(x=>x.Arrival).Select(x=>new BookingRow(x,rooms[x.RoomId],guests[x.GuestId],tariffs[x.TariffId])).ToList();ApplyBookingFilter();Cleanings=db.Cleanings.AsNoTracking().ToList().OrderByDescending(x=>x.CreatedAt).Select(x=>new CleaningRow(x,rooms[x.RoomId])).ToList();}
 [RelayCommand] private void EditBooking(string mode)=>Run(()=>{var b=mode=="edit"?SelectedBooking?.Item:null;if(mode=="edit"&&b==null){MessageBox.Show("Выберите бронирование.");return;}if(b!=null&&b.Status!="Забронировано")throw new Exception("Изменение доступно до заселения.");var editor=new Views.BookingEditor(b,Rooms,catalog.Read<Guest>(),Tariffs){Owner=Application.Current.MainWindow};if(editor.ShowDialog()==true)Refresh();});
 [RelayCommand] private void BookingAction(string action)=>Run(()=>{if(SelectedBooking==null)throw new Exception("Выберите бронирование.");if(MessageBox.Show("Подтвердить действие?","Бронирование",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;new BookingService().Transition(SelectedBooking.Item.Id,action);Refresh();});
 [RelayCommand] private void CompleteCleaning()=>Run(()=>{if(SelectedCleaning==null)throw new Exception("Выберите задание.");new CleaningService().Complete(SelectedCleaning.Item.Id);Refresh();});
 [RelayCommand] private void GuestHistory()=>Run(()=>{if(SelectedGuest==null)throw new Exception("Выберите гостя.");var rows=allBookings.Where(x=>x.Item.GuestId==SelectedGuest.Id).Select(x=>$"{x.Room}: {x.Arrival:dd.MM.yyyy} — {x.Departure:dd.MM.yyyy}, {x.Status}");var text=string.Join("\n",rows);MessageBox.Show(text.Length==0?"История пуста.":text,"История проживания");});
 [ObservableProperty] private List<ExtraService> extraServices=new();
 [ObservableProperty] private ExtraService? selectedExtraService;
 [RelayCommand] private void OpenCharges()=>Run(()=>{if(SelectedBooking==null)throw new Exception("Выберите бронирование.");new Views.ChargesEditor(SelectedBooking.Item.Id){Owner=Application.Current.MainWindow}.ShowDialog();Refresh();});
}
