using System;
using System.Collections.Generic;

namespace DGSG.Infraestructure.Model
{
    public partial class ResguardoTelefoniaArchivosCJF
    {
        public int Id { get; set; }
        public int FkResguardo { get; set; }
        public string Guid { get; set; }
        public string NombreOriginal { get; set; }
        public int lenght { get; set; }
        public string contentType { get; set; }
        public DateTime FechaCarga { get; set; }
    }
}
