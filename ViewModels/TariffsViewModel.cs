using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniHotel.Models;
using MiniHotel.Services;
using MiniHotel.Data;
using System.Windows;
namespace MiniHotel.ViewModels;
public partial class TariffsViewModel : ObservableObject {
 [ObservableProperty] private List<Tariff> tariffs=new();
 [ObservableProperty] private Tariff? selectedTariff;
}
