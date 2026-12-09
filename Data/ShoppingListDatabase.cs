using SQLite; //api asincron
using System;
using System.Collections.Generic;
using System.Text;
using TamasDariaLab7.Models;

namespace TamasDariaLab7.Data
{
    public class ShoppingListDatabase //contine operatiile de creare, citire etc
    {
        SQLiteAsyncConnection? database;

        //creeaza conexiunea
        async Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            if (database is not null)
                return database;

            database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
            await database.CreateTableAsync<ShopList>();
            return database;
        }

        public async Task<List<ShopList>> GetShopListsAsync()
        {
            var db = await GetConnectionAsync();
            return await db.Table<ShopList>()
                .OrderByDescending(s => s.Date)
                .ToListAsync();
        }

        public async Task<ShopList?> GetShopListAsync(int id)
        {
            var db = await GetConnectionAsync();
            return await db.Table<ShopList>()
                .Where(s => s.ID == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveShopListAsync(ShopList sList)
        {
            var db = await GetConnectionAsync();
            return sList.ID !=0 //daca e 0 inseamna ca e o lista noua pt ca inca nu a apucat sa fie incrementat in bd, i se aloca memorie noua deci incepe de la 0
                ? await db.UpdateAsync(sList)
                : await db.InsertAsync(sList);
        }

        public async Task<int> DeleteShopListAsync(ShopList sList)
        {
            var db = await GetConnectionAsync();
            return await db.DeleteAsync(sList);
        }

        public async Task<List<ShopList>> SearchShopListsAsync(string text)
        {
            var db = await GetConnectionAsync();//mereu incepi cu conectare, await ca sa fie async conectarea
            return await db.Table<ShopList>() //si la return await ca fie dat async rezultatul
                .Where(s => s.Description.Contains(text))
                .OrderByDescending(d => d.Date)
                .ToListAsync(); //nu trb sa fie nullable pt ca doar return o lista goala

        }
    }
}
