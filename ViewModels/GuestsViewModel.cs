using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniHotel.Models;
using MiniHotel.Services;
using MiniHotel.Data;
using System.Windows;
namespace MiniHotel.ViewModels;
public partial class GuestsViewModel : ObservableObject {
 private readonly Action<Action> run;
 public GuestsViewModel(Action<Action> run){this.run=run;}
 [ObservableProperty] private List<Guest> guests=new();
 [ObservableProperty] private string search="";
 [ObservableProperty] private Guest? selectedGuest;
 internal void Filter(){Guests=new GuestService().Read().Where(x=>x.FullName.Contains(Search,StringComparison.OrdinalIgnoreCase)||x.Phone.Contains(Search)).ToList();}
 partial void OnSearchChanged(string value)=>run(Filter);
}
