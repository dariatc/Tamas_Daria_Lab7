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
}