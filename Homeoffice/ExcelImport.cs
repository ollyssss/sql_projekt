using System;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using System.Linq;
using ClosedXML.Excel;

static class ExcelImport
{
    public static void Importieren(SQLiteConnection connection)
    {
        string[] dateien = Directory.GetFiles(Directory.GetCurrentDirectory())
            .Where(datei => !Path.GetFileName(datei).StartsWith("~$", StringComparison.Ordinal))
            .Where(datei => datei.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ||
                            datei.EndsWith(".xlsm", StringComparison.OrdinalIgnoreCase))
            .ToArray();
        int neu = 0;
        int doppelt = 0;

        // Bei einem Fehler wird der ganze Import zurückgenommen.
        using var transaction = connection.BeginTransaction();
        foreach (string datei in dateien)
        {
            using var workbook = new XLWorkbook(datei);
            var sheet = workbook.Worksheet(1);
            string nachname = sheet.Cell("B3").GetString().Trim();
            string vorname = sheet.Cell("B4").GetString().Trim();
            int letzteZeile = sheet.LastRowUsed().RowNumber();

            for (int zeile = 7; zeile <= letzteZeile; zeile++)
            {
                if (sheet.Cell(zeile, 1).IsEmpty())
                    continue;

                DateTime datum = sheet.Cell(zeile, 1).GetDateTime();
                string taetigkeit = sheet.Cell(zeile, 2).GetString().Trim();
                string[] uhrzeiten = sheet.Cell(zeile, 3).GetString().Split('-');
                TimeSpan beginn = UhrzeitLesen(uhrzeiten[0]);
                TimeSpan ende = UhrzeitLesen(uhrzeiten[1]);
                if (beginn > ende)
                {
                    TimeSpan tausch = beginn;
                    beginn = ende;
                    ende = tausch;
                }

                int minuten = DauerInMinutenLesen(sheet.Cell(zeile, 4));
                string vorgesetzter = sheet.Cell(zeile, 5).GetString().Trim();

                using var command = connection.CreateCommand();
                command.Transaction = transaction;
                // Die UNIQUE-Regel in SQLite erkennt bereits gespeicherte Zeilen.
                command.CommandText = @"
                    INSERT INTO arbeitszeiten
                        (nachname, vorname, datum, taetigkeit, beginn, ende, minuten, vorgesetzter)
                    VALUES
                        ($nachname, $vorname, $datum, $taetigkeit, $beginn, $ende, $minuten, $vorgesetzter)
                    ON CONFLICT (nachname, vorname, datum, taetigkeit, beginn, ende, minuten, vorgesetzter)
                    DO NOTHING";
                command.Parameters.AddWithValue("$nachname", nachname);
                command.Parameters.AddWithValue("$vorname", vorname);
                command.Parameters.AddWithValue("$datum", datum.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                command.Parameters.AddWithValue("$taetigkeit", taetigkeit);
                command.Parameters.AddWithValue("$beginn", beginn.ToString(@"hh\:mm"));
                command.Parameters.AddWithValue("$ende", ende.ToString(@"hh\:mm"));
                command.Parameters.AddWithValue("$minuten", minuten);
                command.Parameters.AddWithValue("$vorgesetzter", vorgesetzter);

                if (command.ExecuteNonQuery() == 1)
                    neu++;
                else
                    doppelt++;
            }
        }

        transaction.Commit();
        Console.WriteLine($"Dateien: {dateien.Length}, importiert: {neu}, doppelt: {doppelt}");
    }

    static TimeSpan UhrzeitLesen(string text)
    {
        text = text.Trim();
        if (!text.Contains(':'))
            text += ":00";
        return TimeSpan.Parse(text, CultureInfo.InvariantCulture);
    }

    static int DauerInMinutenLesen(IXLCell zelle)
    {
        // Je nach Zellformat liefert Excel die Dauer als Uhrzeit, Zeitspanne oder Text.
        TimeSpan dauer;
        if (zelle.DataType == XLDataType.DateTime)
            dauer = zelle.GetDateTime().TimeOfDay;
        else if (!zelle.TryGetValue<TimeSpan>(out dauer))
            dauer = UhrzeitLesen(zelle.GetString());

        return (int)Math.Round(dauer.TotalMinutes);
    }
}
