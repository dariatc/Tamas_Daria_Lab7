using TamasDariaLab7.Data;
using TamasDariaLab7.Models;


namespace TamasDariaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;
    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    //Se executa de fiecare data cand pagina este vizibila, deci si la revenire
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlert("Fara conexiune", "Verificati conexiunea la internet.", "OK");
            return;
        }
        try
        {
            collectionView.ItemsSource = await service.GetShopListsAsync();
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlert("Eroare", $"Nu s-au putut incarca listele de cumparaturi." +
                $" Detalii: {ex.Message}", "OK");
        }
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
        if (e.CurrentSelection.FirstOrDefault() is not ShopList shopList)
        {
            return;
        }

        //deselectam elementul ca aceeasi lista sa nu poata fi aleasa din nou
        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object> //naviagre se face cu shell.current.gotoasync si transmite paginii listpage in dictionar cu cheie ShopList
        {
            ["ShopList"] = shopList
        });
    }

    async void OnSearch(object? sender, TextChangedEventArgs e)
    {
        var text = e.NewTextValue;

        try
        {

            collectionView.ItemsSource = string.IsNullOrWhiteSpace(text)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(text);
        }
        catch(HttpRequestException ex)
        {
            await DisplayAlert("Eroare", $"Nu s-au putut incarca listele de cumparaturi." +
                $" Detalii: {ex.Message}", "OK");
        }

        //    //daca e goala lista DIN FUNCTIA SEARCH, oricum am in xaml la collectionview.empty un text
        //    //daca e goala de la INCEPUT in text, inseamna ca nu s-a trimis nimic

    }

    async void OnRefresh(object? sender, EventArgs e)
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlert("Fara conexiune", "Verificati conexiunea la internet.", "OK");
            return;
        }
        try
        {
            collectionView.ItemsSource = await service.GetShopListsAsync();
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlert("Eroare", $"Nu s-au putut incarca listele de cumparaturi." +
                $" Detalii: {ex.Message}", "OK");
        }
        finally
        {
            refre.IsRefreshing = false;
        }

    }
}
