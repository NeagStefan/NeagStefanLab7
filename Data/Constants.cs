namespace NeagStefanLab7.Data;

public static class Constants
{
    public const string DatabaseFilename = "ShoppingList.db3";

    public const SQLite.SQLiteOpenFlags Flags =
        // deschide baza de date pentru citire și scriere
        SQLite.SQLiteOpenFlags.ReadWrite |
        // creează baza de date dacă nu există
        SQLite.SQLiteOpenFlags.Create |
        // permite accesul din mai multe fire de execuție
        SQLite.SQLiteOpenFlags.SharedCache;

    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}
