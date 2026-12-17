using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniHotel.Models;
using MiniHotel.Services;
using MiniHotel.Data;
using System.Windows;
namespace MiniHotel.ViewModels;
public partial class CleaningViewModel : ObservableObject {
 [ObservableProperty] private List<MainViewModel.CleaningRow> cleanings=new();
 [ObservableProperty] private MainViewModel.CleaningRow? selectedCleaning;
}
