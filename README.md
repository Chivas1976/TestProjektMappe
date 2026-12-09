# Aufgabenverwaltung – C# / .NET 9

Eine strukturierte Konsolenanwendung zur lokalen Verwaltung
von Aufgaben, entwickelt als persönliches C#-Lernprojekt.

## Funktionen

- Aufgaben hinzufügen, anzeigen und bearbeiten
- Aufgaben als erledigt markieren
- Aufgaben mit Sicherheitsabfrage löschen
- Übersicht offener und erledigter Aufgaben
- Dauerhafte Datenspeicherung im JSON-Format
- Validierung von Benutzereingaben
- Behandlung von Dateizugriffsfehlern

## Technologien

- C#
- .NET 9
- Objektorientierte Programmierung (OOP)
- System.Text.Json
- Visual Studio 2022
- Git und GitHub

## Projektstruktur

| Komponente | Verantwortung |
|---|---|
| Program.cs | Einstiegspunkt der Anwendung |
| Models | Datenmodell |
| Services | Geschäftslogik und Aufgabenverwaltung |
| Storage | JSON-Datenspeicherung |
| UI | Konsolenmenü und Benutzerinteraktion |

## Anwendung starten

1. Repository klonen.
2. Projektmappe in Visual Studio öffnen.
3. Anwendung mit Strg + F5 starten.
4. Gewünschte Funktion im Menü auswählen.

## Datenspeicherung

Die Aufgaben werden lokal gespeichert:

`%LOCALAPPDATA%\VO Web Solutions\Aufgabenverwaltung\aufgaben.json`

## Qualitätssicherung

Die Kernfunktionen, JSON-Persistenz und Eingabevalidierung
wurden manuell getestet.

Die gezielte Simulation von Dateizugriffsfehlern steht noch aus.

## Autor

VO Web Solutions

Persönliches Lern- und Portfolio-Projekt.
