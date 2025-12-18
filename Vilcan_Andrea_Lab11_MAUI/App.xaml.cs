using Vilcan_Andrea_Lab11_MAUI.Data;

namespace Vilcan_Andrea_Lab11_MAUI;

public partial class App : Application
{
    public static ShoppingListDatabase Database { get; private set; } = null!;

    public App()
    {
        InitializeComponent();

        Database = new ShoppingListDatabase(new RestService());
        MainPage = new NavigationPage(new ListEntryPage());
    }
}