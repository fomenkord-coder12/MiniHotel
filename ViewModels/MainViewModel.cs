using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniHotel.Models;
using MiniHotel.Services;
namespace MiniHotel.ViewModels;
public partial class MainViewModel : ObservableObject
{
    private readonly NavigationService navigation = new();
    public string[] Pages { get; } = ["Шахматка", "Номера и категории", "Гости", "Бронирования", "Уборка", "Тарифы", "Доп. услуги"];
    [ObservableProperty] private string currentPage = "Шахматка";
    [ObservableProperty] private RoomPreview? selectedRoom;
    public RoomPreview[] Rooms { get; } = Enumerable.Range(0,12).Select(i => new RoomPreview((i<6?101+i:201+i-6).ToString(), new[]{"Стандарт","Комфорт","Люкс"}[i/4], new[]{"Свободно","Занято","Свободно","Грязно","Занято","Свободно","Занято","Свободно","Грязно","Свободно","Свободно","Занято"}[i])).ToArray();
    public int FreeCount => Rooms.Count(r=>r.Status=="Свободно");
    public int OccupiedCount => Rooms.Count(r=>r.Status=="Занято");
    public int DirtyCount => Rooms.Count(r=>r.Status=="Грязно");
    [RelayCommand] private void Navigate(string page) { navigation.Navigate(page); CurrentPage=navigation.CurrentPage; SelectedRoom=null; }
    [RelayCommand] private void SelectRoom(RoomPreview room) => SelectedRoom=room;
}
