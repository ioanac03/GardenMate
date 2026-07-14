using System;
using System.Collections.Generic;
using System.Text;
using SP2026.Infrastructure.Entities;

namespace SP2026.Business.Models
{
    // Modelul acesta este pentru a nu se afisa ID-ul in JSON, nu complica cu nimic clasele,
    // Doar trebuia sa schimb parametrii.
    public class PlantCreateModel
    {
        public required string Name { get; set; }

        public DateOnly PlantingDate { get; set; }

        public double TempMax { get; set; }
    }
}
