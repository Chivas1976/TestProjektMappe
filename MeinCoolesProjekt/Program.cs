// Copyright (c) 2026 VO Web Solutions

using System.Text;
using System.Text.Json;
using MeinCoolesProjekt.Storage;
using MeinCoolesProjekt.Services;
using MeinCoolesProjekt.UI;

Console.OutputEncoding = Encoding.UTF8;

try
{
    var speicher = new JsonSpeicher();

    var aufgabenService = new AufgabenService(speicher);

    var menue = new KonsolenMenue(aufgabenService);

    menue.Starten();
}
catch (JsonException)
{
    FehlerAnzeigen(
        "Die gespeicherten Aufgabendaten sind ungültig.");
}
catch (IOException)
{
    FehlerAnzeigen(
        "Beim Dateizugriff ist ein Fehler aufgetreten.");
}
catch (UnauthorizedAccessException)
{
    FehlerAnzeigen(
        "Keine Berechtigung für den Dateizugriff.");
}

static void FehlerAnzeigen(string meldung)
{
    Console.ForegroundColor = ConsoleColor.Red;

    Console.WriteLine($"Fehler: {meldung}");

    Console.ResetColor();

    Environment.ExitCode = 1;
}