using System;
using System.Collections.Generic;
using System.Text;
using TamasDariaLab7.Models;

namespace TamasDariaLab7.Data
{
    public interface IShopListService
    {
        Task<List<ShopList>> GetShopListsAsync();
        Task SaveShopListAsync(ShopList slist);
        Task DeleteShopListAsync(ShopList slist);
        Task <List<ShopList>> SearchShopListsAsync(string text);
    }
}
