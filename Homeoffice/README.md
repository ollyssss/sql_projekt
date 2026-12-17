# Homeoffice

Dennis Kruse und Stanislav Pavlishyn

## Windows x64

Das ZIP vollständig entpacken. In PowerShell im Ordner mit der Datei `Homeoffice.sln` ausführen. Die veröffentlichte Version enthält die .NET-Laufzeit.

```powershell
$exe = ".\bin\Release\net8.0-windows\win-x64\publish\homeoffice.exe"
& $exe /show
& $exe /imp
& $exe /time
```

Die mitgelieferte Datenbank enthält bereits sechs Beispieleinträge. Für einen ersten Import in eine leere Datenbank die Excel-Datei in einen neuen Ordner kopieren und von dort die EXE mit vollständigem Pfad und `/imp` aufrufen.

## Visual Studio

`Homeoffice.sln` in Visual Studio 2022 ab Version 17.8 mit .NET 8 SDK öffnen. NuGet-Pakete wiederherstellen und die Lösung neu erstellen. Im Startmenü neben dem grünen Pfeil das gewünschte Profil auswählen und mit Strg+F5 starten. Das Arbeitsverzeichnis ist der Projektordner.

Alternativ im Projektordner ausführen.

```text
dotnet run --no-launch-profile -- /n
dotnet run --no-launch-profile -- /imp
dotnet run --no-launch-profile -- /show
dotnet run --no-launch-profile -- /count
dotnet run --no-launch-profile -- /max
dotnet run --no-launch-profile -- /time
```

## Excel-Import

`/imp` liest alle Dateien mit der Endung `.xlsx` oder `.xlsm` im aktuellen Arbeitsordner. Der Dateiname ist frei wählbar, zum Beispiel `Homeoffice-Stundenzettel-Muster.xlsx` oder `September 2024.xlsx`. Temporäre Excel-Dateien mit dem Präfix `~$` werden ignoriert. Alte `.xls`-Dateien zuerst als `.xlsx` speichern.

Das erste Tabellenblatt muss dem Muster entsprechen. Nachname und Vorname stehen in B3 und B4. Ab Zeile 7 enthalten die Spalten A bis E Datum, Tätigkeit, Arbeitszeit, Dauer und Vorgesetzten.

Im Arbeitsordner liegt auch die Datenbank `homeoffice.db`. Sie wird beim ersten Zugriff angelegt und bei weiteren Importen ergänzt.

Mit der mitgelieferten Beispieldatei werden beim ersten Import sechs Einträge gespeichert und eine Dublette übersprungen. Beim zweiten Import kommen null Einträge hinzu. Der längste Eintrag dauert 5:00 Stunden am 02.09.2024. Die Gesamtzeit für Max Mustermann beträgt 18:45 Stunden.

Die Arbeitsdauer kommt aus der Spalte „Zeit (h)“. Bei vertauschten Uhrzeiten werden Beginn und Ende getauscht. Eine Zeile in der Beispieldatei enthält die Dauer 0:30 bei einem Intervall von 13:00 bis 16:30. Gespeichert wird die eingetragene Dauer.

## Veröffentlichung

`dotnet publish Homeoffice.csproj -c Release` erzeugt die eigenständig lauffähige Windows-Version. Für die Weitergabe den gesamten Ordner `bin\Release\net8.0-windows\win-x64\publish` kopieren.
