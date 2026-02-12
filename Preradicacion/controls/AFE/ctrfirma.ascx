<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ctrfirma.ascx.cs" Inherits="controls_AFE_ctrfirma" %>
<%--<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
<link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />--%>
<%--<div class="container my-4">--%>

<!-- HEADER GENERAL -->
<div class="card shadow-sm mb-4">
    <div class="card-body d-flex align-items-start flex-wrap" style="border-left: 8px solid #0d6efd;">

        <!-- Bloque izquierda -->
        <div>
            <div class="text-primary font-weight-bold" style="font-size: 1.2rem;">
                <i class="bi bi-file-earmark-text-fill mr-2"></i>
                Formulario:
                    <asp:Label ID="lblNumeroFormulario" runat="server" Text=""></asp:Label>
            </div>

            <div class="text-muted small">
                Fecha solicitud:
                    <asp:Label ID="lblFechaRadicacion" runat="server" Text=""></asp:Label>
            </div>
        </div>

        <div class="ml-auto">
            <asp:Label ID="lblEstadoGeneral" runat="server"
                CssClass="badge badge-warning text-dark px-3 py-2"
                Style="font-size: 0.9rem;">
            </asp:Label>

                 
        </div>

    </div>
</div>

<!-- TARJETAS DE FIRMANTES -->
<div class="row">
    <!-- COTIZANTE -->
    <div class="col-lg-4">
        <div class="card card-firmante border-info shadow-sm h-100">
            <div class="card-header bg-info text-white font-weight-bold">
                <i class="bi bi-person-fill mr-1"></i>
                    <asp:Label ID="lblUsuario" runat="server"
                        CssClass=""></asp:Label>
            </div>
            <div class="card-body">
                <div class="mb-2">
                    <span class="d-block">Estado:</span>
                    <asp:Label ID="lblEstadoCotizante"
                        runat="server"
                        CssClass="badge badge-danger"
                        Style="font-size: 0.8rem;">
                    </asp:Label>
                </div>

                <div class="mb-2">
                    <span class="d-block">Enlace de firma:</span>
                    <div class="input-group input-group-sm">
                        <asp:TextBox ID="txtUrlCotizante" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                        <div class="input-group-append">
                            <span class="input-group-text copy-btn"
                                title="Copiar"
                                style="cursor: pointer;"
                                onclick="copiarUrl('<%= txtUrlCotizante.ClientID %>')">
                                <i class="bi bi-clipboard"></i>
                            </span>
                        </div>
                    </div>
                </div>

                <asp:Button ID="btnFirmaCotizanteLocal"
                    runat="server"
                    CssClass="btn btn-outline-primary btn-block mb-2"
                    Text="Firmar Localmente"
                    OnClientClick="abrirModalFirma('cotizante'); return false;" />

                <asp:Button ID="btnFirmaCotizanteCorreo"
                    runat="server"
                    CssClass="btn btn-outline-success btn-block"
                    Text="Enviar Correo"
                    OnClick="btnFirmaCotizanteCorreo_Click" />
            </div>
        </div>
    </div>

    <!-- EMPLEADOR -->
    <div class="col-lg-4" runat="server" id="divEmpleador">
        <div class="card card-firmante border-warning shadow-sm h-100">
            <div class="card-header bg-warning font-weight-bold">
                <i class="bi bi-building mr-1"></i>Empleador
            </div>
            <div class="card-body">
                <div class="mb-2">
                    <span class="d-block">Estado:</span>
                    <asp:Label ID="lblEstadoEmpleador"
                        runat="server"
                        CssClass="badge badge-danger"
                        Style="font-size: 0.8rem;">
                    </asp:Label>
                </div>

                <div class="mb-2">
                    <span class="d-block">Enlace de firma:</span>
                    <div class="input-group input-group-sm">
                        <asp:TextBox ID="txtUrlEmpleador" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                        <%--<small class="text-muted">
                            El enlace se enviará automáticamente al empleador cuando presione "Enviar Correo".
                        </small>
                        <asp:HiddenField ID="hfUrlEmpleador" runat="server" />--%>
                        <div class="input-group-append">
                            <span class="input-group-text copy-btn"
                                title="Copiar"
                                style="cursor: pointer;"
                                onclick="copiarUrl('<%= txtUrlEmpleador.ClientID %>')">
                                <i class="bi bi-clipboard"></i>
                            </span>
                        </div>
                    </div>
                </div>

                <asp:Button ID="btnFirmaEmpleadorLocal"
                    runat="server"
                    CssClass="btn btn-outline-primary btn-block mb-2"
                    Text="Firmar Localmente"
                    OnClientClick="abrirModalFirma('empleador'); return false;" />

                <asp:Button ID="btnFirmaEmpleadorCorreo"
                    runat="server"
                    CssClass="btn btn-outline-success btn-block"
                    Text="Enviar Correo"
                    OnClick="btnFirmaEmpleadorCorreo_Click" />
            </div>
        </div>
    </div>

    <!-- ENTE -->
    <div class="col-lg-4" runat="server" id="divEnte">
        <div class="card card-firmante border-secondary shadow-sm h-100">
            <div class="card-header bg-secondary text-white font-weight-bold">
                <i class="bi bi-bank mr-1"></i>Ente
            </div>
            <div class="card-body">
                <div class="mb-2">
                    <span class="d-block">Estado:</span>
                    <asp:Label ID="lblEstadoEnte"
                        runat="server"
                        CssClass="badge badge-danger"
                        Style="font-size: 0.8rem;">
                    </asp:Label>
                </div>

                <div class="mb-2">
                    <span class="d-block">Enlace de firma:</span>
                    <div class="input-group input-group-sm">
                        <%--<asp:TextBox ID="txtUrlEnte" runat="server"
                            CssClass="form-control" ReadOnly="true" />--%>
                        <small class="text-muted">
                            El enlace se enviará automáticamente al ente cuando presione "Enviar Correo".
                        </small>
                         <asp:HiddenField ID="hfUrlEnte" runat="server" />
                        <%--<div class="input-group-append">
                            <span class="input-group-text copy-btn"
                                title="Copiar"
                                style="cursor: pointer;"
                                onclick="copiarUrl('<%= txtUrlEnte.ClientID %>')">
                                <i class="bi bi-clipboard"></i>
                            </span>
                        </div>--%>
                    </div>
                </div>

                <asp:Button ID="btnFirmaEnteLocal"
                    runat="server"
                    CssClass="btn btn-outline-primary btn-block mb-2"
                    Text="Firmar Localmente"
                    OnClientClick="abrirModalFirma('ente'); return false;" />

                <asp:Button ID="btnFirmaEnteCorreo"
                    runat="server"
                    CssClass="btn btn-outline-success btn-block"
                    Text="Enviar Correo"
                    OnClick="btnFirmaEnteCorreo_Click" />
            </div>
        </div>
    </div>
</div>

<div class="row col-md-12 col-lg-12 mt-3">
    <asp:Literal ID="lstErrors" runat="server" />
</div>

<div class="card shadow-sm mt-4">
    <div class="card-body">
        <div class="row">
            <div class="col-md-12">                
                <asp:Button ID="btnFin" runat="server"
                    CssClass="btn btn-primary btn-block" Text="Finalizar Proceso" OnClick="btnFin_Click" />              
            </div>
        </div>
    </div>
</div>
<%--<div class="card shadow-sm mt-4">
    <%--<div class="card-header bg-white font-weight-bold">
            Documento final
        </div>
    <div class="card-body">

        <div class="row">
            <!-- Col izquierda: botones PDF -->
            <div class="col-md-4">
                <div class="mb-2">
                    <asp:Button ID="btnVerPdf"
                        runat="server"
                        CssClass="btn btn-outline-primary btn-sm mb-2 mr-2"
                        Text="Previsualizar PDF" />

                    <asp:Button ID="btnDescargarPdf"
                        runat="server"
                        CssClass="btn btn-outline-secondary btn-sm mb-2"
                        Text="Descargar PDF" />
                </div>
            </div>

            <!-- Col derecha: enviar por correo -->
            <div class="col-md-8">
                <label class="small font-weight-bold d-block">
                    Correo destino
                </label>

                <div class="input-group input-group-sm mb-2">
                    <asp:TextBox ID="txtCorreoEnvio"
                        runat="server"
                        CssClass="form-control"
                        placeholder="ej: cliente@correo.com" />

                    <div class="input-group-append">
                        <span class="input-group-text">
                            <i class="bi bi-envelope-fill"></i>
                        </span>
                        <asp:Button ID="btnEnviarPdfCorreo"
                            runat="server"
                            CssClass="btn btn-success"
                            Text="Enviar PDF al afiliado" />
                    </div>
                </div>

                <small class="form-text text-muted">Se enviará el PDF con las firmas registradas.
                </small>
            </div>
        </div>

    </div>
</div>--%>

<!-- MODAL FIRMA LOCAL -->
<div class="modal fade" id="modalFirma" tabindex="-1" role="dialog" aria-hidden="true">
    <div class="modal-dialog modal-xl modal-dialog-centered" role="document" style="max-width: 900px;">
        <div class="modal-content">
            <div class="modal-header py-2 bg-primary text-white">
                <h5 class="modal-title">
                    <i class="bi bi-pencil-square mr-2"></i>Firma Digital en Línea
                </h5>
                <button type="button" class="close text-white" data-dismiss="modal" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>

            <div class="modal-body p-0" style="height: 80vh;">
                <iframe id="iframeFirma"
                    src=""
                    style="border: 0; width: 100%; height: 100%;"></iframe>
            </div>
        </div>
    </div>
</div>

<asp:HiddenField ID="hfIdFormulario" runat="server" Value="123" />

<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>

<script>
    // ========= UTIL: copiar URL =========
    function copiarUrl(txtId) {
        var input = document.getElementById(txtId);
        input.select();
        input.setSelectionRange(0, 99999);
        navigator.clipboard.writeText(input.value);
    }

    // ========= Abrir modal con el firmante correcto =========
    function abrirModalFirma(firmante) {
        // firmante = "cotizante" | "empleador" | "ente"
        // mapeo para slot
        var slotMap = {
            "cotizante": "1",
            "empleador": "2",
            "ente": "3"
        };

        // según firmante, tomar la URL que ya visualizas en el textbox
        var urlFirma;
        if (firmante === "cotizante")
            urlFirma = document.getElementById('<%= txtUrlCotizante.ClientID %>').value;
            else if (firmante === "empleador")
                urlFirma = document.getElementById('<%= txtUrlEmpleador.ClientID %>').value;
            else
                urlFirma = document.getElementById('<%= hfUrlEnte.ClientID %>').value;

        // Le agrego marca para saber que estoy desde modal (padre)
        // esto nos sirve en FirmaAFE.aspx
        if (urlFirma.indexOf("&fromModal=1") === -1)
            urlFirma += "&fromModal=1";

        document.getElementById('iframeFirma').src = urlFirma;

        //var modal = new bootstrap.Modal(document.getElementById('modalFirma'));
        //modal.show();
        $('#modalFirma').modal('show');
    }

    // ========= Escuchar mensaje desde iframe =========
    window.addEventListener("message", function (event) {
        // Puedes validar event.origin si quieres seguridad
        if (!event.data || event.data.tipo !== "FIRMA_COMPLETADA") return;

        // 1. Cerrar modal
        //var modalEl = document.getElementById('modalFirma');
        //var modal = bootstrap.Modal.getInstance(modalEl);
        //if (modal) modal.hide();
        $('#modalFirma').modal('hide');

        // 2. Actualizar servidor vía AJAX (llama WebMethod)
        fetch('wizard.aspx/MarcarFirmanteComoFirmado', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json; charset=utf-8'
            },
            body: JSON.stringify({
                slot: event.data.slot // "1","2","3"
            })
        })
            .then(r => r.json())
            .then(r => {
                // r.d retorna algo tipo "OK"
                // 3. Refrescar visualmente paneles SIN recargar
                refrescarUI(event.data.slot);
            })
            .catch(err => console.error(err));
    });

    // ========= Refrescar UI cliente =========
    function refrescarUI(slot) {

        // slot "1"=cotizante, "2"=empleador, "3"=ente
        var map = {
            "1": {
                lbl: '<%= lblEstadoCotizante.ClientID %>',
                    btn1: '<%= btnFirmaCotizanteLocal.ClientID %>',
                    btn2: '<%= btnFirmaCotizanteCorreo.ClientID %>'
                },
                "2": {
                    lbl: '<%= lblEstadoEmpleador.ClientID %>',
                    btn1: '<%= btnFirmaEmpleadorLocal.ClientID %>',
                    btn2: '<%= btnFirmaEmpleadorCorreo.ClientID %>'
                },
                "3": {
                    lbl: '<%= lblEstadoEnte.ClientID %>',
                    btn1: '<%= btnFirmaEnteLocal.ClientID %>',
                    btn2: '<%= btnFirmaEnteCorreo.ClientID %>'
                }
            };

            var info = map[slot];
            if (!info) return;

            // Cambiar badge firmante
            var lbl = document.getElementById(info.lbl);
            lbl.textContent = "Firma realizada";
            lbl.className = "badge bg-success badge-estado";

            // Deshabilitar botones
            document.getElementById(info.btn1).disabled = true;
            document.getElementById(info.btn2).disabled = true;

            // Actualizar estado general visual:
            //  Vamos a consultar el servidor para saber global (todos firmaron? etc)
            fetch('wizard.aspx/VerificarEstadoGeneral', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json; charset=utf-8'
                },
                body: JSON.stringify({})
            })
                .then(r => r.json())
                .then(r => {
                    var estado = r.d; // "COMPLETADO" | "EN_PROCESO" | "PENDIENTE"
                    var lblGeneral = document.getElementById('<%= lblEstadoGeneral.ClientID %>');
                if (estado === "COMPLETADO") {
                    lblGeneral.textContent = "Firmas completadas";
                    lblGeneral.className = "badge bg-success px-3 py-2 fs-6";
                } else if (estado === "EN_PROCESO") {
                    lblGeneral.textContent = "Firmas en proceso";
                    lblGeneral.className = "badge bg-info text-white px-3 py-2 fs-6";
                } else {
                    lblGeneral.textContent = "Pendiente de firmas";
                    lblGeneral.className = "badge bg-warning text-dark px-3 py-2 fs-6";
                }
            });
    }
</script>
