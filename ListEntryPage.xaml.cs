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

    private void ToolbarItem_Clicked(object sender, EventArgs e)
    {

    }
}