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
 public int FreeCount=>RoomsModule.Rooms.Count(r=>r.Status=="Свободно"); public int OccupiedCount=>RoomsModule.Rooms.Count(r=>r.Status=="Занято"); public int DirtyCount=>RoomsModule.Rooms.Count(r=>r.Status=="Грязно");
  public RoomsViewModel RoomsModule {get;}=new();
 public GuestsViewModel GuestsModule {get;}
 public TariffsViewModel TariffsModule {get;}=new();
 public ServicesViewModel ServicesModule {get;}=new();
 public BookingsViewModel BookingsModule {get;}=new();
 public CleaningViewModel CleaningModule {get;}=new();
 public MainViewModel(){GuestsModule=new GuestsViewModel(Run);Run(()=>{using var db=new HotelDbContext();db.Initialize();Refresh();});}
 private void Run(Action action){try{action();}catch(Exception e){MessageBox.Show(e.GetBaseException().Message,"Ошибка",MessageBoxButton.OK,MessageBoxImage.Warning);}}
 private void Refresh(){RefreshOperations();ServicesModule.ExtraServices=new ExtraServiceService().Read();RoomsModule.Rooms=new RoomService().Read().OrderBy(x=>x.Number).ToList(); RoomsModule.Categories=catalog.Read<RoomCategory>(); TariffsModule.Tariffs=new TariffService().Read(); GuestsModule.Filter(); OnPropertyChanged(nameof(FreeCount));OnPropertyChanged(nameof(OccupiedCount));OnPropertyChanged(nameof(DirtyCount));}
 [RelayCommand] private void Navigate(string page){navigation.Navigate(page);CurrentPage=navigation.CurrentPage;RoomsModule.SelectedRoom=null;}
 [RelayCommand] private void SelectRoom(Room room)=>RoomsModule.SelectedRoom=room;
 private void Edit(string kind,bool existing){Run(()=>{var editor=new Views.CatalogEditor(kind,existing?(object?) (kind switch{"room"=>(object?)RoomsModule.SelectedRoom,"category"=>RoomsModule.SelectedCategory,"guest"=>GuestsModule.SelectedGuest,"tariff"=>TariffsModule.SelectedTariff,"service"=>ServicesModule.SelectedExtraService,_=>null}):null,RoomsModule.Categories); if(existing&&!editor.HasExisting){MessageBox.Show("Выберите запись.");return;} editor.Owner=Application.Current.MainWindow; if(editor.ShowDialog()==true){Refresh();}});}
 [RelayCommand] private void Add(string kind)=>Edit(kind,false);
 [RelayCommand] private void Change(string kind)=>Edit(kind,true);
 [RelayCommand] private void Remove(string kind){Run(()=>{if(MessageBox.Show("Удалить выбранную запись?","Подтверждение",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;switch(kind){case "service" when ServicesModule.SelectedExtraService!=null:new ExtraServiceService().Delete(ServicesModule.SelectedExtraService.Id);break;case "room" when RoomsModule.SelectedRoom!=null:new RoomService().Delete(RoomsModule.SelectedRoom.Id);break;case "category" when RoomsModule.SelectedCategory!=null:catalog.Delete<RoomCategory>(RoomsModule.SelectedCategory.Id);break;case "guest" when GuestsModule.SelectedGuest!=null:new GuestService().Delete(GuestsModule.SelectedGuest.Id);break;case "tariff" when TariffsModule.SelectedTariff!=null:new TariffService().Delete(TariffsModule.SelectedTariff.Id);break;default:MessageBox.Show("Выберите запись.");break;}Refresh();});}
 public record BookingRow(Booking Item,string Room,string Guest,string Tariff){public DateTime Arrival=>Item.Arrival;public DateTime Departure=>Item.Departure;public string Status=>Item.Status;public decimal Total=>Item.CalculateTotal();}
 public record CleaningRow(Cleaning Item,string Room){public DateTime CreatedAt=>Item.CreatedAt;public DateTime? CompletedAt=>Item.CompletedAt;public string Status=>Item.Status;}
 private void RefreshOperations(){using var db=new HotelDbContext();var rooms=db.Rooms.ToDictionary(x=>x.Id,x=>x.Number);var guests=db.Guests.ToDictionary(x=>x.Id,x=>x.FullName);var tariffs=db.Tariffs.ToDictionary(x=>x.Id,x=>x.Name);BookingsModule.allBookings=db.Bookings.AsNoTracking().Include(x=>x.Charges).ToList().OrderByDescending(x=>x.Arrival).Select(x=>new BookingRow(x,rooms[x.RoomId],guests[x.GuestId],tariffs[x.TariffId])).ToList();BookingsModule.ApplyBookingFilter();CleaningModule.Cleanings=db.Cleanings.AsNoTracking().ToList().OrderByDescending(x=>x.CreatedAt).Select(x=>new CleaningRow(x,rooms[x.RoomId])).ToList();}
 [RelayCommand] private void EditBooking(string mode)=>Run(()=>{var b=mode=="edit"?BookingsModule.SelectedBooking?.Item:null;if(mode=="edit"&&b==null){MessageBox.Show("Выберите бронирование.");return;}if(b!=null&&b.Status!="Забронировано")throw new Exception("Изменение доступно до заселения.");var editor=new Views.BookingEditor(b,RoomsModule.Rooms,new GuestService().Read(),TariffsModule.Tariffs){Owner=Application.Current.MainWindow};if(editor.ShowDialog()==true)Refresh();});
 [RelayCommand] private void BookingAction(string action)=>Run(()=>{if(BookingsModule.SelectedBooking==null)throw new Exception("Выберите бронирование.");if(MessageBox.Show("Подтвердить действие?","Бронирование",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;new BookingService().Transition(BookingsModule.SelectedBooking.Item.Id,action);Refresh();});
 [RelayCommand] private void CompleteCleaning()=>Run(()=>{if(CleaningModule.SelectedCleaning==null)throw new Exception("Выберите задание.");new CleaningService().Complete(CleaningModule.SelectedCleaning.Item.Id);Refresh();});
 [RelayCommand] private void GuestHistory()=>Run(()=>{if(GuestsModule.SelectedGuest==null)throw new Exception("Выберите гостя.");var rows=BookingsModule.allBookings.Where(x=>x.Item.GuestId==GuestsModule.SelectedGuest.Id).Select(x=>$"{x.Room}: {x.Arrival:dd.MM.yyyy} — {x.Departure:dd.MM.yyyy}, {x.Status}");var text=string.Join("\n",rows);MessageBox.Show(text.Length==0?"История пуста.":text,"История проживания");});
 [RelayCommand] private void OpenCharges()=>Run(()=>{if(BookingsModule.SelectedBooking==null)throw new Exception("Выберите бронирование.");new Views.ChargesEditor(BookingsModule.SelectedBooking.Item.Id){Owner=Application.Current.MainWindow}.ShowDialog();Refresh();});
}
