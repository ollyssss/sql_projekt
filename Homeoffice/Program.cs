using System;
using System.Data.SQLite;
using System.Globalization;
using System.Text;

class Program
{
    static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (args.Length != 1)
        {
            Console.WriteLine("Aufruf: homeoffice.exe /n | /imp | /show | /count | /max | /time");
            return 1;
        }

        string option = args[0].ToLowerInvariant();
        if (option == "/n")
        {
            Console.WriteLine("Dennis Kruse");
            Console.WriteLine("Stanislav Pavlishyn");
            return 0;
        }

        if (option != "/imp" && option != "/show" && option != "/count" &&
            option != "/max" && option != "/time")
        {
            Console.WriteLine("Unbekannter Befehl: " + args[0]);
            return 1;
        }

        try
        {
            using var connection = new SQLiteConnection("Data Source=homeoffice.db");
            connection.Open();
            using var schema = connection.CreateCommand();
            schema.CommandText = @"
                CREATE TABLE IF NOT EXISTS arbeitszeiten (
                    id INTEGER PRIMARY KEY,
                    nachname TEXT NOT NULL,
                    vorname TEXT NOT NULL,
                    datum TEXT NOT NULL,
                    taetigkeit TEXT NOT NULL,
                    beginn TEXT NOT NULL,
                    ende TEXT NOT NULL,
                    minuten INTEGER NOT NULL,
                    vorgesetzter TEXT NOT NULL,
                    UNIQUE (nachname, vorname, datum, taetigkeit, beginn, ende, minuten, vorgesetzter)
                )";
            schema.ExecuteNonQuery();

            switch (option)
            {
                case "/imp":
                    ExcelImport.Importieren(connection);
                    break;
                case "/show":
                    Anzeigen(connection);
                    break;
                case "/count":
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "SELECT COUNT(*) FROM arbeitszeiten";
                        Console.WriteLine("Einträge: " + command.ExecuteScalar());
                    }
                    break;
                case "/max":
                    MaximumAnzeigen(connection);
                    break;
                case "/time":
                    GesamtzeitenAnzeigen(connection);
                    break;
            }

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Fehler: " + ex.Message);
            return 1;
        }
    }

    static void Anzeigen(SQLiteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT id, nachname, vorname, datum, taetigkeit, beginn, ende, minuten, vorgesetzter
            FROM arbeitszeiten
            ORDER BY datum, beginn, id";
        using var reader = command.ExecuteReader();
        Console.WriteLine("ID | Nachname | Vorname | Datum | Tätigkeit | Beginn | Ende | Zeit (h) | Vorgesetzter");
        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetInt64(0)} | {reader.GetString(1)} | {reader.GetString(2)} | " +
                $"{DatumFormatieren(reader.GetString(3))} | {reader.GetString(4)} | {reader.GetString(5)} | " +
                $"{reader.GetString(6)} | {ZeitFormatieren(reader.GetInt64(7))} | {reader.GetString(8)}");
        }
    }

    static void MaximumAnzeigen(SQLiteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT datum, minuten
            FROM arbeitszeiten
            ORDER BY minuten DESC, datum, id
            LIMIT 1";
        using var reader = command.ExecuteReader();
        if (reader.Read())
            Console.WriteLine($"Längste Arbeitszeit: {ZeitFormatieren(reader.GetInt64(1))} am {DatumFormatieren(reader.GetString(0))}");
        else
            Console.WriteLine("Keine Einträge vorhanden.");
    }

    static void GesamtzeitenAnzeigen(SQLiteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT nachname, vorname, SUM(minuten)
            FROM arbeitszeiten
            GROUP BY nachname, vorname
            ORDER BY nachname, vorname";
        using var reader = command.ExecuteReader();
        Console.WriteLine("Nachname | Vorname | Gesamtzeit (h)");
        while (reader.Read())
            Console.WriteLine($"{reader.GetString(0)} | {reader.GetString(1)} | {ZeitFormatieren(reader.GetInt64(2))}");
    }

    static string DatumFormatieren(string datum)
    {
        return DateTime.ParseExact(datum, "yyyy-MM-dd", CultureInfo.InvariantCulture)
            .ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
    }

    static string ZeitFormatieren(long minuten)
    {
        return $"{minuten / 60}:{minuten % 60:00}";
    }
}
