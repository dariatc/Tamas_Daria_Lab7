using SQLite;
using TamasDariaLab7.Data;
using TamasDariaLab7.Models;

namespace TamasDariaLab7;

public partial class ListPage : ContentPage, IQueryAttributable	
{

	readonly ShoppingListDatabase database;
    public ListPage(ShoppingListDatabase database)
	{
		InitializeComponent();
		this.database = database;
	}

   //primeste parametrii transmisi prin gotoasync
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
        if(string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlert("Date incomplete",
                "Introduceti descrierea listei de cumparaturi",
                "OK"); 
            return; //titlu, mesaj, buton
        }

        slist.Date = DateTime.Now;
        try
        {
            await database.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch(SQLiteException)
        {
            await DisplayAlert("Eroare", "Exista deja o lista cu aceasta descriere", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        
        if(slist.ID != 0)
        {
            bool confirm = await DisplayAlert("Confirmare stergere", $"Stergeti lista '{ slist.Description}' ?", "Da", "Nu");
            if(!confirm)
            {
                return;
            }

            await database.DeleteShopListAsync(slist);
        }
        await Shell.Current.GoToAsync(".."); //revine la pag anterioara
    }
}