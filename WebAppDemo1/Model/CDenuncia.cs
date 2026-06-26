using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAppDemo1.Model
{
    public class CDenuncia
    {
        public int pKDenuncia { get; set; }

        public DateTime FechaReg { get; set; }
        public DateTime FechaSuceso { get; set; }

        public string Descripcion { get; set; }

        public int fkTipo { get; set; }

        public int fkStatus { get; set; }
    }
}