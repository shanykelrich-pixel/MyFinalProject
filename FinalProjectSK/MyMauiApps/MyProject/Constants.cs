
using SQLite;
using Microsoft.Maui.Storage;
using System.IO;

namespace MyWay
{
    public static class Constants
    {
        public const string DatabaseFilename = "MyWaySQLite.db3";

        public const SQLiteOpenFlags Flags =
            SQLiteOpenFlags.ReadWrite |
            SQLiteOpenFlags.Create |
            SQLiteOpenFlags.SharedCache;

        public static string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
    }
}
