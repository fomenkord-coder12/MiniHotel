using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniHotel.Models;
using MiniHotel.Services;
using MiniHotel.Data;
using System.Windows;
namespace MiniHotel.ViewModels;
public partial class RoomsViewModel : ObservableObject {
 [ObservableProperty] private Room? selectedRoom;
 [ObservableProperty] private List<Room> rooms=new();
 [ObservableProperty] private List<RoomCategory> categories=new();
 [ObservableProperty] private RoomCategory? selectedCategory;
}
