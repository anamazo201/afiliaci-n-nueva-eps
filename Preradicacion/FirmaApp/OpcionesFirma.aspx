<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OpcionesFirma.aspx.cs" Inherits="FirmaApp_OpcionesFirma" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Opciones de Firma</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />

    <style>
        .card-firmante { min-width: 360px; }
        .badge-estado { font-size: .8rem; }
        .copy-btn { cursor:pointer; }
    </style>

    
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container my-4">
            
            <!-- HEADER GENERAL -->
            <div class="card shadow-sm mb-4">
                <div class="card-body d-flex justify-content-between align-items-start flex-wrap"
                        style="border-left:8px solid #0d6efd;">
                    <div>
                        <div class="text-primary fw-bold fs-4">
                            <i class="bi bi-file-earmark-text-fill me-2"></i>
                            Formulario:
                            <asp:Label ID="lblNumeroFormulario" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="text-muted small">
                            Radicado el:
                            <asp:Label ID="lblFechaRadicacion" runat="server" Text=""></asp:Label>
                        </div>
                    </div>
                    <asp:Label ID="lblEstadoGeneral" runat="server"
                                CssClass="badge bg-warning text-dark px-3 py-2 fs-6">
                    </asp:Label>
                </div>
            </div>           

            <!-- TARJETAS DE FIRMANTES -->
            <div class="row g-3">
                <!-- COTIZANTE -->
                <div class="col-lg-4">
                    <div class="card card-firmante border-info shadow-sm h-100">
                        <div class="card-header bg-info text-white fw-bold">
                            <i class="bi bi-person-fill me-1"></i> Cotizante
                        </div>
                        <div class="card-body">
                            <div class="mb-2">
                                Estado:
                                <asp:Label ID="lblEstadoCotizante"
                                            runat="server"
                                            CssClass="badge bg-danger badge-estado">
                                </asp:Label>
                            </div>
                            <div class="mb-2">
                                Enlace de firma:
                                <div class="input-group input-group-sm">
                                    <asp:TextBox ID="txtUrlCotizante" runat="server"
                                                    CssClass="form-control" ReadOnly="true" />
                                    <span class="input-group-text copy-btn" title="Copiar"
                                            onclick="copiarUrl('<%= txtUrlCotizante.ClientID %>')">
                                        <i class="bi bi-clipboard"></i>
                                    </span>
                                </div>
                            </div>

                            <asp:Button ID="btnFirmaCotizanteLocal"
                                        runat="server" CssClass="btn btn-outline-primary w-100 mb-2"
                                        Text="Firmar Localmente" OnClientClick="abrirModalFirma('cotizante'); return false;" />

                            <asp:Button ID="btnFirmaCotizanteCorreo"
                                        runat="server" CssClass="btn btn-outline-success w-100"
                                        Text="Enviar Correo" OnClick="btnFirmaCotizanteCorreo_Click" />
                        </div>
                    </div>
                </div>

                <!-- EMPLEADOR -->
                <div class="col-lg-4" runat="server" id="divEmpleador">
                    <div class="card card-firmante border-warning shadow-sm h-100">
                        <div class="card-header bg-warning fw-bold">
                            <i class="bi bi-building me-1"></i> Empleador
                        </div>
                        <div class="card-body">
                            <div class="mb-2">
                                Estado:
                                <asp:Label ID="lblEstadoEmpleador"
                                            runat="server"
                                            CssClass="badge bg-danger badge-estado">
                                </asp:Label>
                            </div>
                            <div class="mb-2">
                                Enlace de firma:
                                <div class="input-group input-group-sm">
                                    <asp:TextBox ID="txtUrlEmpleador" runat="server"
                                                    CssClass="form-control" ReadOnly="true" />
                                    <span class="input-group-text copy-btn" title="Copiar"
                                            onclick="copiarUrl('<%= txtUrlEmpleador.ClientID %>')">
                                        <i class="bi bi-clipboard"></i>
                                    </span>
                                </div>
                            </div>

                            <asp:Button ID="btnFirmaEmpleadorLocal"
                                        runat="server" CssClass="btn btn-outline-primary w-100 mb-2"
                                        Text="Firmar Localmente" OnClientClick="abrirModalFirma('empleador'); return false;" />

                            <asp:Button ID="btnFirmaEmpleadorCorreo"
                                        runat="server" CssClass="btn btn-outline-success w-100"
                                        Text="Enviar Correo" OnClick="btnFirmaEmpleadorCorreo_Click" />
                        </div>
                    </div>
                </div>

                <!-- ENTE -->
                <div class="col-lg-4" runat="server" id="divEnte">
                    <div class="card card-firmante border-secondary shadow-sm h-100">
                        <div class="card-header bg-secondary text-white fw-bold">
                            <i class="bi bi-bank me-1"></i> Ente
                        </div>
                        <div class="card-body">
                            <div class="mb-2">
                                Estado:
                                <asp:Label ID="lblEstadoEnte"
                                            runat="server"
                                            CssClass="badge bg-danger badge-estado">
                                </asp:Label>
                            </div>
                            <div class="mb-2">
                                Enlace de firma:
                                <div class="input-group input-group-sm">
                                    <asp:TextBox ID="txtUrlEnte" runat="server"
                                                    CssClass="form-control" ReadOnly="true" />
                                    <span class="input-group-text copy-btn" title="Copiar"
                                            onclick="copiarUrl('<%= txtUrlEnte.ClientID %>')">
                                        <i class="bi bi-clipboard"></i>
                                    </span>
                                </div>
                            </div>

                            <asp:Button ID="btnFirmaEnteLocal"
                                        runat="server"
                                        CssClass="btn btn-outline-primary w-100 mb-2"
                                        Text="Firmar Localmente"
                                        OnClientClick="abrirModalFirma('ente'); return false;" />

                            <asp:Button ID="btnFirmaEnteCorreo"
                                        runat="server"
                                        CssClass="btn btn-outline-success w-100"
                                        Text="Enviar Correo"
                                        OnClick="btnFirmaEnteCorreo_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="card shadow-sm mt-4">
              <div class="card-header bg-white fw-bold">
                Documento final
              </div>
              <div class="card-body">
            
                <!-- 3. Campo correo para envío -->
                <div class="row">
                    <div class="col-md-4">
                        <!-- 2. Botones acción -->
                        <div class="d-flex flex-wrap gap-2">
                          <asp:Button ID="btnVerPdf"
                                      runat="server"
                                      CssClass="btn btn-outline-primary"
                                      Text="Previsualizar PDF"/>

                          <asp:Button ID="btnDescargarPdf"
                                      runat="server"
                                      CssClass="btn btn-outline-secondary"
                                      Text="Descargar PDF"/>

                  
                        </div>
                    </div>
                  <div class="col-md-8">
                    <label class="form-label small">
                      Correo destino
                    </label>
                    <div class="input-group">
                      <asp:TextBox ID="txtCorreoEnvio"
                                   runat="server"
                                   CssClass="form-control form-control-sm"
                                   placeholder="ej: cliente@correo.com" />
                      <span class="input-group-text">
                        <i class="bi bi-envelope-fill"></i>
                      </span>
                        <asp:Button ID="btnEnviarPdfCorreo"
                              runat="server"
                              CssClass="btn btn-success"
                              Text="Enviar PDF al afiliado" />
                    </div>
                    <div class="form-text">
                      Se enviará el PDF con las firmas registradas.
                    </div>
                  </div>
                </div>

              </div>
            </div>
           
         
        </div>

        


        <!-- MODAL FIRMA LOCAL -->
        <div class="modal fade" id="modalFirma" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog modal-xl modal-dialog-centered" style="max-width:900px;">
                <div class="modal-content">
                    <div class="modal-header py-2">
                        <h5 class="modal-title">
                            <i class="bi bi-pencil-square me-2"></i> Firma Digital en Línea
                        </h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"
                                aria-label="Close"></button>
                    </div>
                    <div class="modal-body p-0">
                        <iframe id="iframeFirma"
                                src=""
                                style="border:0;width:100%;height:600px;"></iframe>
                    </div>
                </div>
            </div>
        </div>

        <asp:HiddenField ID="hfIdFormulario" runat="server" Value="123" />
    </form>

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
                urlFirma = document.getElementById('<%= txtUrlEnte.ClientID %>').value;

            // Le agrego marca para saber que estoy desde modal (padre)
            // esto nos sirve en FirmaAFE.aspx
            if (urlFirma.indexOf("&fromModal=1") === -1)
                urlFirma += "&fromModal=1";

            document.getElementById('iframeFirma').src = urlFirma;

            var modal = new bootstrap.Modal(document.getElementById('modalFirma'));
            modal.show();
        }

        // ========= Escuchar mensaje desde iframe =========
        window.addEventListener("message", function (event) {
            // Puedes validar event.origin si quieres seguridad
            if (!event.data || event.data.tipo !== "FIRMA_COMPLETADA") return;

            // 1. Cerrar modal
            var modalEl = document.getElementById('modalFirma');
            var modal = bootstrap.Modal.getInstance(modalEl);
            if (modal) modal.hide();

            // 2. Actualizar servidor vía AJAX (llama WebMethod)
            fetch('OpcionesFirma.aspx/MarcarFirmanteComoFirmado', {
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
            fetch('OpcionesFirma.aspx/VerificarEstadoGeneral', {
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
</body>
</html>