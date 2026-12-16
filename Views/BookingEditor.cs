using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MiniHotel.Models;
using MiniHotel.Services;
namespace MiniHotel.Views;
public class BookingEditor : Window {
 public BookingEditor(Booking? existing,List<Room> rooms,List<Guest> guests,List<Tariff> tariffs){Title="Карточка бронирования";Width=480;SizeToContent=SizeToContent.Height;WindowStartupLocation=WindowStartupLocation.CenterOwner;Background=new SolidColorBrush(Color.FromRgb(28,32,41));var panel=new StackPanel{Margin=new Thickness(22)};Content=panel;
 void Label(string s)=>panel.Children.Add(new TextBlock{Text=s,Margin=new Thickness(0,8,0,4)});
 ComboBox Combo(string label,object items,string display){Label(label);var c=new ComboBox{ItemsSource=(System.Collections.IEnumerable)items,DisplayMemberPath=display,SelectedValuePath="Id"};panel.Children.Add(c);return c;}
 var room=Combo("Номер",rooms,"Number");var guest=Combo("Гость",guests,"FullName");var tariff=Combo("Тариф",Array.Empty<Tariff>(),"Name");
 room.SelectionChanged+=(_,_)=>{tariff.ItemsSource=tariffs.Where(t=>t.RoomCategoryId==(room.SelectedItem as Room)?.RoomCategoryId).ToList();tariff.SelectedIndex=0;};room.SelectedValue=existing?.RoomId??0;if(room.SelectedIndex<0)room.SelectedIndex=0;guest.SelectedValue=existing?.GuestId??0;if(guest.SelectedIndex<0)guest.SelectedIndex=0;if(existing!=null)tariff.SelectedValue=existing.TariffId;
 Label("Дата заезда");var arrival=new DatePicker{SelectedDate=existing?.Arrival??DateTime.Today};panel.Children.Add(arrival);Label("Дата выезда");var departure=new DatePicker{SelectedDate=existing?.Departure??DateTime.Today.AddDays(1)};panel.Children.Add(departure);
 var total=new TextBlock{Margin=new Thickness(0,12,0,8)};panel.Children.Add(total);
 void Update(){if(tariff.SelectedItem is Tariff t&&arrival.SelectedDate is DateTime a&&departure.SelectedDate is DateTime d){var price=existing!=null&&existing.TariffId==t.Id?existing.DailyPrice:t.DailyPrice;total.Text=$"Проживание: {Math.Max(0,(d-a).Days)*price:N2} руб.";}else total.Text="Выберите тариф и даты.";}
 tariff.SelectionChanged+=(_,_)=>Update();arrival.SelectedDateChanged+=(_,_)=>Update();departure.SelectedDateChanged+=(_,_)=>Update();Update();
 var save=new Button{Content="Сохранить"};panel.Children.Add(save);save.Click+=(_,_)=>{try{if(room.SelectedValue is not int r||guest.SelectedValue is not int g||tariff.SelectedValue is not int t||arrival.SelectedDate is not DateTime a||departure.SelectedDate is not DateTime d)throw new Exception("Заполните все поля.");new BookingService().Save(existing?.Id??0,r,g,t,a,d);DialogResult=true;}catch(Exception ex){MessageBox.Show(ex.GetBaseException().Message,"Ошибка");}};var cancel=new Button{Content="Отмена"};panel.Children.Add(cancel);cancel.Click+=(_,_)=>DialogResult=false;
 }
}
