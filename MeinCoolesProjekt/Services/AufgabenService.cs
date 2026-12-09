// Copyright (c) 2026 VO Web Solutions

using MeinCoolesProjekt.Models;
using MeinCoolesProjekt.Storage;

namespace MeinCoolesProjekt.Services
{
    /// <summary>
    /// Verwaltet die Geschäftslogik der Aufgabenverwaltung.
    /// </summary>
    public class AufgabenService
    {
        private readonly JsonSpeicher _speicher;
        private readonly List<Aufgabe> _aufgaben;

        public AufgabenService(JsonSpeicher speicher)
        {
            _speicher = speicher;
            _aufgaben = _speicher.Laden();
        }

        public IReadOnlyList<Aufgabe> AlleAufgaben()
        {
            return _aufgaben.AsReadOnly();
        }

        public void Hinzufuegen(string titel, string beschreibung)
        {
            if (string.IsNullOrWhiteSpace(titel))
            {
                throw new ArgumentException(
                    "Der Titel darf nicht leer sein.");
            }

            var aufgabe = new Aufgabe
            {
                Titel = titel.Trim(),
                Beschreibung = beschreibung.Trim()
            };

            _aufgaben.Add(aufgabe);
            Speichern();
        }

        public bool Bearbeiten(
            Guid id, string titel, string beschreibung)
        {
            if (string.IsNullOrWhiteSpace(titel))
            {
                throw new ArgumentException(
                    "Der Titel darf nicht leer sein.");
            }

            var aufgabe = AufgabeFinden(id);

            if (aufgabe == null)
            {
                return false;
            }

            aufgabe.Titel = titel.Trim();
            aufgabe.Beschreibung = beschreibung.Trim();

            Speichern();
            return true;
        }

        public bool Abschliessen(Guid id)
        {
            var aufgabe = AufgabeFinden(id);

            if (aufgabe == null)
            {
                return false;
            }

            aufgabe.IstErledigt = true;

            Speichern();
            return true;
        }

        public bool Loeschen(Guid id)
        {
            var aufgabe = AufgabeFinden(id);

            if (aufgabe == null)
            {
                return false;
            }

            _aufgaben.Remove(aufgabe);

            Speichern();
            return true;
        }

        private Aufgabe? AufgabeFinden(Guid id)
        {
            return _aufgaben.FirstOrDefault(a => a.Id == id);
        }

        private void Speichern()
        {
            _speicher.Speichern(_aufgaben);
        }
    }
}