using TamasDariaLab7.Data;
using TamasDariaLab7.Models;


namespace TamasDariaLab7;

public partial class ListEntryPage : ContentPage
{
	readonly ShoppingListDatabase database;
    public ListEntryPage(ShoppingListDatabase database)
	{
		InitializeComponent();
        this.database = database;
    }

    //Se executa de fiecare data cand pagina este vizibila, deci si la revenire
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        collectionView.ItemsSource = await database.GetShopListsAsync();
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
}