<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebAppDemo1._Default" %>


<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
    /* Forzamos de raíz que el DropDownList no se aplaste ni herede alturas raras */
    #MainContent_ddlTipoIncidencia, 
    select.form-control {
        display: block !important;
        width: 100% !important;
        height: calc(2.25rem + 2px) !important; /* Altura estándar perfecta de Bootstrap 4 */
        padding: .375rem .75rem !important;
        font-size: 1rem !important;
        font-weight: 400 !important;
        line-height: 1.5 !important;
    }
</style>
    <main>
        <div class="container mt-4">
            <div class="row">
                <div class="col-md-12 text-center">
                    <h1 class="display-4 font-weight-bold" style="color: #f97316;"><i class="fa-solid fa-truck-moving"></i>Movilidad Pesada</h1>
                    <p class="lead">Control de Bitácora e Incidencias en Ruta - Tulancingo</p>
                    <hr />
                </div>
            </div>

            <div class="row mb-3">
                <div class="col-md-12 text-right">
                    <button type="button" class="btn btn-primary btn-lg" data-toggle="modal" data-target="#modalIncidencia">
                        <i class="fa-solid fa-plus"></i>Reportar Incidencia en Ruta
                    </button>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <div class="table-responsive">
                        <asp:GridView ID="GridView1" runat="server" CssClass="table table-striped table-bordered table-hover text-center" AutoGenerateColumns="true">
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>

        <div class="modal fade" id="modalIncidencia" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
            <div class="modal-dialog modal-dialog-centered" role="document">
                <div class="modal-content" style="background-color: #1e293b; color: #f8fafc;">
                    <div class="modal-header" style="border-bottom: 1px solid #334155;">
                        <h5 class="modal-title" id="exampleModalLabel" style="font-weight: bold; color: #f97316;">Registrar Percance en Ruta</h5>
                        <button type="button" class="close text-white" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">

                        <div class="form-group">
                            <label for="ddlTipoIncidencia" style="font-weight: 600;">Tipo de Incidencia Logística:</label>
                            <asp:DropDownList ID="ddlTipoIncidencia" runat="server" CssClass="form-control" Style="background-color: #0f172a; color: #cbd5e1; border: 1px solid #475569; height: 45px !important; padding: 6px 12px;"></asp:DropDownList>
                        </div>

                        <div class="form-group">
                            <label for="txtDetalles" style="font-weight: 600;">Detalles y Ubicación del Suceso:</label>
                            <asp:TextBox ID="txtDetalles" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control" placeholder="Ej. Unidad T-204 varada por falla de frenos en km 45..." Style="background-color: #0f172a; color: #cbd5e1; border: 1px solid #475569;"></asp:TextBox>
                        </div>

                        <div class="form-group">
                            <label for="txtFechaHora" style="font-weight: 600;">Fecha y Hora del Evento:</label>
                            <asp:TextBox ID="txtFechaHora" runat="server" TextMode="DateTimeLocal" CssClass="form-control" Style="background-color: #0f172a; color: #cbd5e1; border: 1px solid #475569;"></asp:TextBox>
                        </div>

                    </div>
                    <div class="modal-footer" style="border-top: 1px solid #334155;">
                        <button type="button" class="btn btn-secondary" data-dismiss="modal">Cancelar</button>
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar Reporte" CssClass="btn btn-success" OnClick="btnGuardar_Click" />
                    </div>
                </div>
            </div>
        </div>
        <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js"></script>
        <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    </main>

</asp:Content>
