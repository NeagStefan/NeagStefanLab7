using NeagStefanLab7.Data;
using NeagStefanLab7.Models;

namespace NeagStefanLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    // Se execută de fiecare dată când pagina devine vizibilă,
    // deci și la revenirea din pagina ListPage.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        collectionView.ItemsSource = await database.SearchShopListsAsync(searchBar.Text);
    }

    // Sarcina 1: la modificarea textului afișăm doar listele care conțin textul
    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        collectionView.ItemsSource = await database.SearchShopListsAsync(e.NewTextValue);
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        // deselectăm elementul, ca aceeași listă să poată fi aleasă din nou
        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}
