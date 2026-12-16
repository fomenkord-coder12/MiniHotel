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
 private void Refresh(){Rooms=catalog.Read<Room>().OrderBy(x=>x.Number).ToList(); Categories=catalog.Read<RoomCategory>(); Tariffs=catalog.Read<Tariff>(); Filter(); OnPropertyChanged(nameof(FreeCount));OnPropertyChanged(nameof(OccupiedCount));OnPropertyChanged(nameof(DirtyCount));}
 private void Filter(){Guests=catalog.Read<Guest>().Where(x=>x.FullName.Contains(Search,StringComparison.OrdinalIgnoreCase)||x.Phone.Contains(Search)).ToList();}
 partial void OnSearchChanged(string value)=>Run(Filter);
 [RelayCommand] private void Navigate(string page){navigation.Navigate(page);CurrentPage=navigation.CurrentPage;SelectedRoom=null;}
 [RelayCommand] private void SelectRoom(Room room)=>SelectedRoom=room;
 private void Edit(string kind,bool existing){Run(()=>{var editor=new Views.CatalogEditor(kind,existing?(object?) (kind switch{"room"=>(object?)SelectedRoom,"category"=>SelectedCategory,"guest"=>SelectedGuest,"tariff"=>SelectedTariff,_=>null}):null,Categories); if(existing&&!editor.HasExisting){MessageBox.Show("Выберите запись.");return;} editor.Owner=Application.Current.MainWindow; if(editor.ShowDialog()==true){Refresh();}});}
 [RelayCommand] private void Add(string kind)=>Edit(kind,false);
 [RelayCommand] private void Change(string kind)=>Edit(kind,true);
 [RelayCommand] private void Remove(string kind){Run(()=>{if(MessageBox.Show("Удалить выбранную запись?","Подтверждение",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;switch(kind){case "room" when SelectedRoom!=null:catalog.Delete<Room>(SelectedRoom.Id);break;case "category" when SelectedCategory!=null:catalog.Delete<RoomCategory>(SelectedCategory.Id);break;case "guest" when SelectedGuest!=null:catalog.Delete<Guest>(SelectedGuest.Id);break;case "tariff" when SelectedTariff!=null:catalog.Delete<Tariff>(SelectedTariff.Id);break;default:MessageBox.Show("Выберите запись.");break;}Refresh();});}
}
