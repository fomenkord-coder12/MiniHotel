using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MiniHotel.Models;
using MiniHotel.Services;
namespace MiniHotel.Views;
public class CatalogEditor : Window {
 public bool HasExisting {get;}
 private readonly StackPanel panel=new(){Margin=new Thickness(22)};
 private readonly Dictionary<string,TextBox> fields=new(); private ComboBox? category; private DatePicker? date;
 private void Label(string text)=>panel.Children.Add(new TextBlock{Text=text,Margin=new Thickness(0,8,0,4)});
 private void Field(string key,string label,string value){Label(label);var box=new TextBox{Text=value,Padding=new Thickness(7)};fields[key]=box;panel.Children.Add(box);}
 private string Get(string key){var s=fields[key].Text.Trim();if(s.Length==0)throw new Exception("Заполните обязательные поля.");return s;}
 private void Category(List<RoomCategory> cats,int id){Label("Категория");category=new ComboBox{ItemsSource=cats,DisplayMemberPath="Name",SelectedValuePath="Id",SelectedValue=id};if(id==0)category.SelectedIndex=0;panel.Children.Add(category);}
 private int Cat()=>category?.SelectedValue is int id?id:throw new Exception("Выберите категорию.");
 public CatalogEditor(string kind,object? existing,List<RoomCategory> cats){HasExisting=existing!=null;Title="Карточка записи";Width=460;SizeToContent=SizeToContent.Height;MaxHeight=690;WindowStartupLocation=WindowStartupLocation.CenterOwner;Background=new SolidColorBrush(Color.FromRgb(28,32,41));Content=new ScrollViewer{Content=panel,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
 switch(kind){case "room":var r=existing as Room;Field("number","Номер комнаты",r?.Number??"");Category(cats,r?.RoomCategoryId??0);break;case "category":Field("name","Название",(existing as RoomCategory)?.Name??"");break;case "guest":var g=existing as Guest;Field("name","ФИО",g?.FullName??"");Field("phone","Телефон",g?.Phone??"");Field("series","Серия паспорта (4 цифры)",g?.PassportSeries??"");Field("passport","Номер паспорта (6 цифр)",g?.PassportNumber??"");Label("Дата выдачи");date=new DatePicker{SelectedDate=g?.IssueDate??DateTime.Today};panel.Children.Add(date);Field("issuer","Кем выдан",g?.IssuedBy??"");break;case "tariff":var t=existing as Tariff;Field("name","Название",t?.Name??"");Category(cats,t?.RoomCategoryId??0);Field("price","Цена за сутки, руб.",t?.DailyPrice.ToString()??"");break;}
 var save=new Button{Content="Сохранить",Margin=new Thickness(0,18,0,4)};panel.Children.Add(save);save.Click+=(_,_)=>{try{var service=new CatalogService();switch(kind){case "room":var r=existing as Room;var room=new Room{Id=r?.Id??0,Number=Get("number"),RoomCategoryId=Cat(),Status=r?.Status??"Свободно"};service.Save(room,room.Id);break;case "category":var c=new RoomCategory{Id=(existing as RoomCategory)?.Id??0,Name=Get("name")};service.Save(c,c.Id);break;case "guest":var series=Get("series");var number=Get("passport");if(series.Length!=4||number.Length!=6||!series.All(char.IsAsciiDigit)||!number.All(char.IsAsciiDigit))throw new Exception("Проверьте серию и номер паспорта.");if(date?.SelectedDate is not DateTime d||d>DateTime.Today)throw new Exception("Проверьте дату выдачи.");var g=new Guest{Id=(existing as Guest)?.Id??0,FullName=Get("name"),Phone=Get("phone"),PassportSeries=series,PassportNumber=number,IssueDate=d,IssuedBy=Get("issuer")};service.Save(g,g.Id);break;case "tariff":if(!decimal.TryParse(Get("price"),out var price)||price<=0||price>100000000||decimal.Round(price,2)!=price)throw new Exception("Введите положительную цену с точностью до копеек.");var t=new Tariff{Id=(existing as Tariff)?.Id??0,Name=Get("name"),RoomCategoryId=Cat(),DailyPrice=price};service.Save(t,t.Id);break;}DialogResult=true;}catch(Exception e){MessageBox.Show(e.GetBaseException().Message,"Ошибка сохранения");}};
 var cancel=new Button{Content="Отмена",IsCancel=true};panel.Children.Add(cancel);
 }
}
