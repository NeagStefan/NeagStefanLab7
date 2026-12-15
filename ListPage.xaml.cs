using System.Globalization;
using System.Net;
using NeagStefanLab7.Data;
using NeagStefanLab7.Models;

namespace NeagStefanLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly IShopListService service;

    public ListPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    // Primeste parametrii transmisi prin GoToAsync
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value) && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync("Date incomplete",
                "Introduceți descrierea listei de cumpărături.", "OK");
            return;
        }

        // bugetul trebuie sa fie un numar pozitiv (Laboratorul 7)
        if (!TryParseBudget(budgetEntry.Text, out var budget) || budget <= 0)
        {
            await DisplayAlertAsync("Buget invalid",
                "Bugetul trebuie să fie un număr pozitiv.", "OK");
            return;
        }
        slist.Budget = budget;

        slist.Date = DateTime.Now;
        try
        {
            await service.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
        {
            // Sarcina 2: serviciul a raspuns cu 409, descrierea exista deja
            await DisplayAlertAsync("Descriere duplicată", ex.Message, "OK");
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Lista nu a putut fi salvată: {ex.Message}", "OK");
        }
    }

    static bool TryParseBudget(string? text, out decimal budget)
    {
        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out budget)
            || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out budget);
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        // o lista noua, nesalvata (ID = 0), nu exista inca in baza de date
        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare",
                $"Ștergeți lista „{slist.Description}”?", "Da", "Nu");
            if (!confirm)
                return;

            try
            {
                await service.DeleteShopListAsync(slist);
            }
            catch (HttpRequestException ex)
            {
                await DisplayAlertAsync("Eroare",
                    $"Lista nu a putut fi ștearsă: {ex.Message}", "OK");
                return;
            }
        }

        await Shell.Current.GoToAsync("..");
    }
}
