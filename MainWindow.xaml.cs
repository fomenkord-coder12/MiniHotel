using System.Windows;
using MiniHotel.ViewModels;
namespace MiniHotel;
public partial class MainWindow : Window
{
    public MainWindow() { 
        InitializeComponent(); 
        DataContext = new MainViewModel(); }
}
