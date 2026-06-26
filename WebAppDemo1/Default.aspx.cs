using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppDemo1
{
    public partial class _Default : Page
    {
        // Llamamos a nuestro presentador (el intermediario)
        private Present.WBitacora presenter = new Present.WBitacora();

        protected void Page_Load(object sender, EventArgs e)
        {
            // El !IsPostBack sirve para que los catálogos no se borren o dupliquen 
            // cuando el usuario presione el botón de guardar.
            if (!IsPostBack)
            {
                CargarTablaYCatalogo();
            }
        }

        private void CargarTablaYCatalogo()
        {
            // 1. Limpiamos cualquier rastro previo para evitar duplicados
            ddlTipoIncidencia.Items.Clear();

            try
            {
                System.Data.DataSet ds = presenter.ObtenerCatalogoIncidencias();

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    ddlTipoIncidencia.DataSource = ds;
                    ddlTipoIncidencia.DataTextField = "Descripción"; // Con acento, match con tu SQL
                    ddlTipoIncidencia.DataValueField = "pkTipo";      // Todo junto, match con tu SQL
                    ddlTipoIncidencia.DataBind();
                }
                else
                {
                    // Respaldo de seguridad si el DataSet regresa vacío desde SQL Server
                    InsertarItemsManuales();
                }
            }
            catch (Exception)
            {
                // Respaldo de seguridad si la base de datos se traba o no responde a tiempo
                InsertarItemsManuales();
            }

            // 2. Llenamos la tabla principal (GridView)
            try
            {
                GridView1.DataSource = presenter.ListarBitacora();
                GridView1.DataBind();
            }
            catch (Exception) { /* Evita la pantalla roja si la bitácora inicia vacía */ }
        }

        // Método auxiliar para inyectar datos si la base de datos no responde
        private void InsertarItemsManuales()
        {
            ddlTipoIncidencia.Items.Add(new ListItem("Falla Mecánica/Motor", "1"));
            ddlTipoIncidencia.Items.Add(new ListItem("Bloqueo Vial Tráfico Pesado", "2"));
            ddlTipoIncidencia.Items.Add(new ListItem("Retraso en Caseta/Aduana", "3"));
            ddlTipoIncidencia.Items.Add(new ListItem("Desvío de Ruta Obligatorio", "4"));
            ddlTipoIncidencia.Items.Add(new ListItem("Accidente/Percance de Unidad", "5"));
        }

        // FUNCIÓN 2 y 5: Esta es la acción que se dispara al dar clic en "Guardar Reporte"
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1. Extraemos la información de forma segura para evitar el FormatException
            int tipo = 1; // Valor por defecto (Falla Mecánica)

            if (!string.IsNullOrEmpty(ddlTipoIncidencia.SelectedValue))
            {
                int.TryParse(ddlTipoIncidencia.SelectedValue, out tipo);
            }

            string desc = txtDetalles.Text;

            // Validamos la fecha por si viene vacía de la interfaz
            DateTime fecha = DateTime.Now;
            if (!string.IsNullOrEmpty(txtFechaHora.Text))
            {
                DateTime.TryParse(txtFechaHora.Text, out fecha);
            }

            // 2. Le pedimos al presentador que lo guarde
            bool seGuardo = presenter.GuardarIncidencia(tipo, desc, fecha);

            if (seGuardo)
            {
                txtDetalles.Text = "";
                txtFechaHora.Text = "";

                CargarTablaYCatalogo();

                // FUNCIÓN 5: Alerta SweetAlert2
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    "Swal.fire({ " +
                    "  title: '¡Reporte Registrado!', " +
                    "  text: 'La incidencia en la ruta se guardó con éxito.', " +
                    "  icon: 'success', " +
                    "  timer: 2500, " +
                    "  showConfirmButton: false " +
                    "});", true);
            }
        }
    }
}