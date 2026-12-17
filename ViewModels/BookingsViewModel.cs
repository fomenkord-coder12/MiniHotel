using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniHotel.Models;
using MiniHotel.Services;
using MiniHotel.Data;
using System.Windows;
namespace MiniHotel.ViewModels;
public partial class BookingsViewModel : ObservableObject {
 [ObservableProperty] private List<MainViewModel.BookingRow> bookings=new();
 [ObservableProperty] private string bookingFilter="Все статусы";
 [ObservableProperty] private MainViewModel.BookingRow? selectedBooking;
 internal List<MainViewModel.BookingRow> allBookings=new();
 public string[] BookingStatuses {get;}=["Все статусы","Забронировано","Заселён","Завершено","Отменено"];
 partial void OnBookingFilterChanged(string value)=>ApplyBookingFilter();
 internal void ApplyBookingFilter(){SelectedBooking=null;Bookings=allBookings.Where(x=>BookingFilter=="Все статусы"||x.Status==BookingFilter).ToList();}
}
