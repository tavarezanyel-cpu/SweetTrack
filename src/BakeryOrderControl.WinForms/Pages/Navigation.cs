namespace BakeryOrderControl.WinForms.Pages;

public enum PageId
{
    Home,
    Customers,
    Products,
    Orders
}

/// <summary>Lets a page ask the main window to show another page (everything stays in one window).</summary>
public interface INavigator
{
    void GoTo(PageId page);
}
