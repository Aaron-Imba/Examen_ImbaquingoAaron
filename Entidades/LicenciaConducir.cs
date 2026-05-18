using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace Entidades
{
    public class LicenciaConducir
    {
        public int Id { get; set; }
        public int PuntosLicencia { get; set; }
        public string NombreConductor { get; set; }
        public string TipoLicencia { get; set; } 
        public DateTime FechaCaducidad { get; set; }
        public bool Activa { get; set; }
    }
}
