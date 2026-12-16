# Homeoffice

Dennis Kruse und Stanislav Pavlishyn

## Projekt testen

`Homeoffice.sln` in Visual Studio öffnen. Für den Build wird das .NET 8 SDK oder ein neueres SDK benötigt. Im Terminal im Ordner mit der Lösung ausführen.

```text
dotnet run -- /n
dotnet run -- /imp
dotnet run -- /show
dotnet run -- /count
dotnet run -- /max
dotnet run -- /time
```

Die Excel-Dateien müssen im aktuellen Terminalordner liegen und nach dem Muster `homeoffice_nachname_vorname_nummer.xlsx` benannt sein. Dort liegt auch die Datenbank `homeoffice.db`. Sie wird beim ersten Zugriff angelegt und bei weiteren Importen ergänzt.

Mit der mitgelieferten Beispieldatei werden beim ersten Import sechs Einträge gespeichert und eine Dublette übersprungen. Beim zweiten Import kommen null Einträge hinzu. Der längste Eintrag dauert 5:00 Stunden am 02.09.2024. Die Gesamtzeit für Max Mustermann beträgt 18:45 Stunden.

Die Arbeitsdauer kommt aus der Spalte „Zeit (h)“. Bei vertauschten Uhrzeiten werden Beginn und Ende getauscht. Eine Zeile in der Beispieldatei enthält die Dauer 0:30 bei einem Intervall von 13:00 bis 16:30. Gespeichert wird die eingetragene Dauer.

## Windows-Programm

`dotnet publish Homeoffice.csproj -c Release -r win-x64 --self-contained` erstellt die Windows-Version unter `bin/Release/net8.0/win-x64/publish`. Den gesamten Ordner kopieren. In einer Windows-Eingabeaufforderung den Ordner mit den Excel-Dateien öffnen und `homeoffice.exe /imp` ausführen, bei Bedarf mit dem vollständigen Pfad zur EXE.
