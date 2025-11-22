namespace Adanzarte.Data;

using Microsoft.Data.Sqlite;
using System.IO;

public static class DbInitializer
{
    public static void EnsureDatabase(string dbPath)
    {
        var dir = Path.GetDirectoryName(dbPath)!;
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

        var connectionString = $"Data Source={dbPath}";
        using var conn = new SqliteConnection(connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
        PRAGMA foreign_keys = ON;
        CREATE TABLE IF NOT EXISTS Alumno (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Nombre TEXT NOT NULL,
            Telefono TEXT,
            Email TEXT,
            FechaAlta TEXT NOT NULL
        );";
        cmd.ExecuteNonQuery();
    }
}