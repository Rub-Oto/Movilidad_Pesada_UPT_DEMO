using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient; // Ocupamos esto para los parámetros de SQL
using System.Linq;
using System.Web;
using WebAppDemo1.Model;

namespace WebAppDemo1.Present
{
    public class WBitacora
    {
        private ManagerBD db = new ManagerBD();

        // AJUSTE FUNCIÓN 1: Cargar catálogo usando el GetData del profe
        public DataSet ObtenerCatalogoIncidencias()
        {
            // Como no lleva condiciones, le mandamos 'null' en los parámetros
            return db.GetData("sp_ConsultarTiposIncidencias", null);
        }

        // FUNCIÓN 2: Registrar reporte usando el UpdateData (con transacción)
        public bool GuardarIncidencia(int fkTipo, string descripcion, DateTime fechaSuceso)
        {
            // Creamos la lista de parámetros exactos que pide el método del profe
            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(new SqlParameter("@fkTipoIncidencia", fkTipo));
            parametros.Add(new SqlParameter("@descripcion", descripcion));
            parametros.Add(new SqlParameter("@fechaSuceso", fechaSuceso));
            parametros.Add(new SqlParameter("@fkStatus", 1)); // 1 = Reportado por defecto

            // Llamamos al UpdateData del profe que maneja el Commit y el Rollback automáticamente
            return db.UpdateData("sp_InsertarIncidenciaCarga", parametros.ToArray());
        }

        // FUNCIÓN 3: Listar el histórico en el GridView usando GetData
        public DataSet ListarBitacora()
        {
            return db.GetData("sp_ListarBitacoraViajes", null);
        }
    }
}