using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAppDemo1.Model
{
    public class CBitacora
    {
        // El ID único de cada reporte del camión
        public int pKIncidencia { get; set; }

        // Cuándo se registró en el sistema
        public DateTime FechaReg { get; set; }

        // Cuándo ocurrió el problema en la carretera
        public DateTime FechaSuceso { get; set; }

        // Qué pasó (falla de motor, llanta ponchada, etc.)
        public string Descripcion { get; set; }

        // El ID del tipo de incidente (catálogo de la BD)
        public int fkTipoIncidencia { get; set; }

        // El estatus (1 = Reportado, 2 = En atención, 3 = Solucionado)
        public int fkStatus { get; set; }
    }
}