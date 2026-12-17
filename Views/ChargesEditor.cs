using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MiniHotel.Data;
using MiniHotel.Models;
using MiniHotel.Services;
using Microsoft.EntityFrameworkCore;
namespace MiniHotel.Views;
public class ChargesEditor:Window {
 private readonly int bookingId;
 private readonly ComboBox services=new(){DisplayMemberPath="Name",SelectedValuePath="Id"};
 private readonly TextBox quantity=new(){Text="1"};
 private readonly ListBox charges=new();
 private readonly TextBlock total=new(){FontSize=18,Margin=new Thickness(0,12,0,12)};
 private record ChargeRow(int Id,string Text);
 public ChargesEditor(int id){bookingId=id;Title="Карточка бронирования — начисления";Width=620;Height=570;WindowStartupLocation=WindowStartupLocation.CenterOwner;Background=new SolidColorBrush(Color.FromRgb(28,32,41));
 var p=new StackPanel{Margin=new Thickness(22)};Content=new ScrollViewer{Content=p,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
 p.Children.Add(new TextBlock{Text="Дополнительная услуга / минибар"});p.Children.Add(services);p.Children.Add(new TextBlock{Text="Количество",Margin=new Thickness(0,10,0,4)});p.Children.Add(quantity);
 Button AddButton(string label,Action action){var b=new Button{Content=label,Margin=new Thickness(0,8,0,0)};p.Children.Add(b);b.Click+=(_,_)=>{try{action();}catch(Exception e){MessageBox.Show(e.GetBaseException().Message,"Ошибка");}};return b;}
 AddButton("Начислить",()=>{if(services.SelectedValue is not int sid||!int.TryParse(quantity.Text,out int n))throw new Exception("Выберите услугу и введите количество.");new ExtraServiceService().AddCharge(id,sid,n);Refresh();});
 charges.Height=150;charges.DisplayMemberPath="Text";charges.Background=new SolidColorBrush(Color.FromRgb(34,39,49));charges.Foreground=Brushes.White;p.Children.Add(charges);
 AddButton("Удалить выбранное начисление",()=>{if(charges.SelectedItem is not ChargeRow r)throw new Exception("Выберите начисление.");new ExtraServiceService().RemoveCharge(id,r.Id);Refresh();});p.Children.Add(total);AddButton("Закрыть",()=>Close());Refresh();}
 private void Refresh(){using var db=new HotelDbContext();var all=db.ExtraServices.AsNoTracking().ToList();services.ItemsSource=all;services.SelectedIndex=0;var b=db.Bookings.Include(x=>x.Charges).Single(x=>x.Id==bookingId);charges.ItemsSource=b.Charges.Select(c=>new ChargeRow(c.Id,$"{all.Single(s=>s.Id==c.ExtraServiceId).Name}: {c.Quantity} × {c.UnitPrice:N2} = {c.Quantity*c.UnitPrice:N2} руб.")).ToList();total.Text=$"Проживание: {(b.Departure.Date-b.Arrival.Date).Days*b.DailyPrice:N2} руб.\nУслуги: {b.Charges.Sum(c=>c.Quantity*c.UnitPrice):N2} руб.\nИтого: {b.CalculateTotal():N2} руб.";}
}
