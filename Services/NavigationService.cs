namespace MiniHotel.Services;
public sealed class NavigationService
{
    public string CurrentPage { get; private set; } = "Шахматка";
    public void Navigate(string page) => CurrentPage = page;
}
