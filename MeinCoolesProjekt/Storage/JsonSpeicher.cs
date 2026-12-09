// Copyright (c) 2026 VO Web Solutions

using System.Text.Json;
using MeinCoolesProjekt.Models;

namespace MeinCoolesProjekt.Storage
{
    /// <summary>
    /// Verwaltet das Laden und Speichern von Aufgaben
    /// in einer lokalen JSON-Datei.
    /// </summary>
    public class JsonSpeicher
    {
        private readonly string _dateipfad;

        private readonly JsonSerializerOptions _optionen = new()
        {
            WriteIndented = true
        };

        public JsonSpeicher()
        {
            string ordner = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "VO Web Solutions",
                "Aufgabenverwaltung");

            Directory.CreateDirectory(ordner);

            _dateipfad = Path.Combine(ordner, "aufgaben.json");
        }

        public List<Aufgabe> Laden()
        {
            if (!File.Exists(_dateipfad))
            {
                return new List<Aufgabe>();
            }

            string json = File.ReadAllText(_dateipfad);

            return JsonSerializer.Deserialize<List<Aufgabe>>(json)
                ?? new List<Aufgabe>();
        }

        public void Speichern(List<Aufgabe> aufgaben)
        {
            string json = JsonSerializer.Serialize(aufgaben, _optionen);

            File.WriteAllText(_dateipfad, json);
        }
    }
}