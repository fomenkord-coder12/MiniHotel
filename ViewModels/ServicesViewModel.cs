using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniHotel.Models;
using MiniHotel.Services;
using MiniHotel.Data;
using System.Windows;
namespace MiniHotel.ViewModels;
public partial class ServicesViewModel : ObservableObject {
 [ObservableProperty] private List<ExtraService> extraServices=new();
 [ObservableProperty] private ExtraService? selectedExtraService;
}
