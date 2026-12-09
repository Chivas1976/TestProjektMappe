// Copyright (c) 2026 VO Web Solutions

using MeinCoolesProjekt.Models;
using MeinCoolesProjekt.Services;

namespace MeinCoolesProjekt.UI
{
    /// <summary>
    /// Verwaltet die Konsolenoberfläche und Benutzereingaben.
    /// </summary>
    public class KonsolenMenue
    {
        private readonly AufgabenService _service;

        public KonsolenMenue(AufgabenService service)
        {
            _service = service;
        }

        public void Starten()
        {
            while (true)
            {
                MenueAnzeigen();

                string? auswahl = Console.ReadLine();

                if (auswahl == null || auswahl == "0")
                {
                    Console.WriteLine("Programm wird beendet.");
                    return;
                }

                try
                {
                    switch (auswahl)
                    {
                        case "1":
                            AufgabeHinzufuegen();
                            break;

                        case "2":
                            AufgabenAnzeigen();
                            break;

                        case "3":
                            AufgabeBearbeiten();
                            break;

                        case "4":
                            AufgabeAbschliessen();
                            break;

                        case "5":
                            AufgabeLoeschen();
                            break;

                        default:
                            MeldungAnzeigen(
                                "Ungültige Auswahl.",
                                ConsoleColor.Yellow);
                            break;
                    }
                }
                catch (ArgumentException ex)
                {
                    MeldungAnzeigen(ex.Message, ConsoleColor.Red);
                }
                catch (IOException)
                {
                    MeldungAnzeigen(
                        "Dateizugriff fehlgeschlagen. " +
                        "Das Programm wird beendet.",
                        ConsoleColor.Red);

                    return;
                }
                catch (UnauthorizedAccessException)
                {
                    MeldungAnzeigen(
                        "Keine Berechtigung für den Dateizugriff.",
                        ConsoleColor.Red);

                    return;
                }

                Console.WriteLine();
                Console.WriteLine("Weiter mit Enter ...");
                Console.ReadLine();
            }
        }

        private void MenueAnzeigen()
        {
            //Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("========================================");
            Console.WriteLine("          AUFGABENVERWALTUNG");
            Console.WriteLine("           VO Web Solutions");
            Console.WriteLine("========================================");

            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("[1] Aufgabe hinzufügen");
            Console.WriteLine("[2] Aufgaben anzeigen");
            Console.WriteLine("[3] Aufgabe bearbeiten");
            Console.WriteLine("[4] Aufgabe abschließen");
            Console.WriteLine("[5] Aufgabe löschen");
            Console.WriteLine("[0] Programm beenden");
            Console.WriteLine();

            Console.Write("Ihre Auswahl: ");
        }

        private void AufgabeHinzufuegen()
        {
            Console.Write("Titel: ");
            string titel = Console.ReadLine() ?? string.Empty;

            Console.Write("Beschreibung: ");
            string beschreibung = Console.ReadLine()
                ?? string.Empty;

            _service.Hinzufuegen(titel, beschreibung);

            MeldungAnzeigen(
                "Aufgabe erfolgreich hinzugefügt.",
                ConsoleColor.Green);
        }

        private void AufgabenAnzeigen()
        {
            var aufgaben = _service.AlleAufgaben();

            Console.WriteLine();
            Console.WriteLine("========== AUFGABENLISTE ==========");
            Console.WriteLine();

            if (aufgaben.Count == 0)
            {
                Console.WriteLine("Keine Aufgaben vorhanden.");
                return;
            }

            for (int i = 0; i < aufgaben.Count; i++)
            {
                var aufgabe = aufgaben[i];

                Console.ForegroundColor = aufgabe.IstErledigt
                    ? ConsoleColor.Green
                    : ConsoleColor.Yellow;

                string status = aufgabe.IstErledigt
                    ? "Erledigt"
                    : "Offen";

                Console.WriteLine(
                    $"[{i + 1}] {aufgabe.Titel} - {status}");

                Console.ResetColor();

                Console.WriteLine(
                    $"    Beschreibung: {aufgabe.Beschreibung}");

                Console.WriteLine(
                    $"    Erstellt: {aufgabe.ErstelltAm:dd.MM.yyyy HH:mm}");

                Console.WriteLine();
            }

            int erledigt = aufgaben.Count(a => a.IstErledigt);

            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Gesamt:    {aufgaben.Count}");
            Console.WriteLine($"Offen:     {aufgaben.Count - erledigt}");
            Console.WriteLine($"Erledigt:  {erledigt}");
        }

        private Aufgabe? AufgabeAuswaehlen()
        {
            var aufgaben = _service.AlleAufgaben();

            AufgabenAnzeigen();

            if (aufgaben.Count == 0)
            {
                return null;
            }

            Console.Write("\nAufgabennummer (0 = Abbrechen): ");

            if (!int.TryParse(Console.ReadLine(), out int nummer))
            {
                MeldungAnzeigen(
                    "Bitte eine gültige Nummer eingeben.",
                    ConsoleColor.Yellow);

                return null;
            }

            if (nummer == 0)
            {
                return null;
            }

            if (nummer < 1 || nummer > aufgaben.Count)
            {
                MeldungAnzeigen(
                    "Aufgabe nicht gefunden.",
                    ConsoleColor.Yellow);

                return null;
            }

            return aufgaben[nummer - 1];
        }

        private void AufgabeBearbeiten()
        {
            var aufgabe = AufgabeAuswaehlen();

            if (aufgabe == null)
            {
                return;
            }

            Console.WriteLine($"Aktueller Titel: {aufgabe.Titel}");
            Console.Write("Neuer Titel: ");

            string titel = Console.ReadLine() ?? string.Empty;

            Console.Write("Neue Beschreibung: ");

            string beschreibung = Console.ReadLine()
                ?? string.Empty;

            if (_service.Bearbeiten(
                aufgabe.Id, titel, beschreibung))
            {
                MeldungAnzeigen(
                    "Aufgabe erfolgreich bearbeitet.",
                    ConsoleColor.Green);
            }
        }

        private void AufgabeAbschliessen()
        {
            var aufgabe = AufgabeAuswaehlen();

            if (aufgabe == null)
            {
                return;
            }

            if (aufgabe.IstErledigt)
            {
                MeldungAnzeigen(
                    "Diese Aufgabe ist bereits erledigt.",
                    ConsoleColor.Yellow);

                return;
            }

            if (_service.Abschliessen(aufgabe.Id))
            {
                MeldungAnzeigen(
                    "Aufgabe erfolgreich abgeschlossen.",
                    ConsoleColor.Green);
            }
        }

        private void AufgabeLoeschen()
        {
            var aufgabe = AufgabeAuswaehlen();

            if (aufgabe == null)
            {
                return;
            }

            Console.Write(
                $"Aufgabe '{aufgabe.Titel}' wirklich löschen? (j/n): ");

            string? bestaetigung = Console.ReadLine();

            if (!string.Equals(
                bestaetigung, "j",
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Löschen abgebrochen.");
                return;
            }

            if (_service.Loeschen(aufgabe.Id))
            {
                MeldungAnzeigen(
                    "Aufgabe erfolgreich gelöscht.",
                    ConsoleColor.Green);
            }
        }

        private void MeldungAnzeigen(
            string meldung, ConsoleColor farbe)
        {
            Console.ForegroundColor = farbe;
            Console.WriteLine(meldung);
            Console.ResetColor();
        }
    }
}