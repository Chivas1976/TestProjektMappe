using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// Copyright (c) 2026 VO Web Solutions

namespace MeinCoolesProjekt.Models
{
    /// <summary>
    /// Repräsentiert eine Aufgabe innerhalb der Aufgabenverwaltung.
    /// </summary>
    public class Aufgabe
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Titel { get; set; } = string.Empty;

        public string Beschreibung { get; set; } = string.Empty;

        public DateTime ErstelltAm { get; set; } = DateTime.Now;

        public bool IstErledigt { get; set; } = false;
    }
}
