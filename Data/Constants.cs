using System;
using System.Collections.Generic;
using System.Text;

namespace TamasDariaLab7.Data //pt a retine numele si locatia bd
{
    public class Constants
    {
        public const string DatabaseFilename = "ShopList.db3";

        public const SQLite.SQLiteOpenFlags Flags =
            // open the database in read/write mode
            SQLite.SQLiteOpenFlags.ReadWrite |
            // create the database if it doesn't exist
            SQLite.SQLiteOpenFlags.Create |
            // enable multi-threaded database access
            SQLite.SQLiteOpenFlags.SharedCache;

        public static string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename); //appdatad este folderul de date al aplicatiei, acolo se salveaza fisierul de db
    }
}
