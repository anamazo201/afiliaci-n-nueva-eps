<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ctrFiltrarFormularios.ascx.cs" Inherits="controls_AFE_ctrFiltrarFormularios" %>
<%@ Register src="../MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc2" %>
<link rel="stylesheet" href="//code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css" />
    <script type="text/javascript" src="https://code.jquery.com/jquery-1.12.4.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.12.1/jquery-ui.js"></script>

    <div class="pt-1"></div>

    <div class="callout callout-info">
        <h4 class="text-bold text-info">SISTEMA DE AFILIACIÓN Y NOVEDADES DIGITALES</h4>
        <p>Dashboard seguimiento de solicitudes </p>
    </div>
    <!-- KPI Cards -->
    <div class="row mb-3">
        <div class="col-md-3 col-sm-6">
            <div class="card text-white bg-info mb-2">
                <div class="card-body p-2">
                    <div class="d-flex justify-content-between align-items-center">
                        <div>
                            <div class="small">Pre-radicados</div>
                            <h4 id="kpiPendientes" runat="server" class="mb-0"></h4>
                        </div>
                        <div><i class="fas fa-hourglass-half fa-2x"></i></div>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-md-3 col-sm-6">
            <div class="card text-white bg-success mb-2">
                <div class="card-body p-2">
                    <div class="d-flex justify-content-between align-items-center">
                        <div>
                            <div class="small">Radicados</div>
                            <h4 id="kpiRadicados" runat="server" class="mb-0"></h4>
                        </div>
                        <div><i class="fas fa-check-circle fa-2x"></i></div>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-md-3 col-sm-6">
            <div class="card text-white bg-warning mb-2">
                <div class="card-body p-2">
                    <div class="d-flex justify-content-between align-items-center">
                        <div>
                            <div class="small">Devolución</div>
                            <h4 id="kpiDevolucion" runat="server" class="mb-0"></h4>
                        </div>
                        <div><i class="fas fa-file-alt fa-2x"></i></div>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-md-3 col-sm-6">
            <div class="card text-white bg-danger mb-2">
                <div class="card-body p-2">
                    <div class="d-flex justify-content-between align-items-center">
                        <div>
                            <div class="small">Rechazados</div>
                            <h4 id="kpiRechazados" runat="server" class="mb-0"></h4>
                        </div>
                        <div><i class="fas fa-times-circle fa-2x"></i></div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Filtro colapsable -->
    <%--<div class="card mb-3">
    <div class="card-header p-2 d-flex justify-content-between align-items-center">
        <div>
            <i class="fas fa-filter"></i> Filtro de Búsqueda
        </div>
        <div>
            <button class="btn btn-sm btn-outline-secondary" type="button" data-toggle="collapse" data-target="#panelFiltros" aria-expanded="false" aria-controls="panelFiltros">
                Mostrar / Ocultar
            </button>
        </div>
    </div>
    <div class="collapse" id="panelFiltros">
        <div class="card-body">
            <div class="form-row">
                <div class="form-group col-md-2">
                    <label>Fecha Inicio</label>
                    <asp:TextBox ID="txtFechaInicio" runat="server" CssClass="form-control" placeholder="dd/MM/yyyy"></asp:TextBox>
                </div>
                <div class="form-group col-md-2">
                    <label>Fecha Fin</label>
                    <asp:TextBox ID="txtFechaFin" runat="server" CssClass="form-control" placeholder="dd/MM/yyyy"></asp:TextBox>
                </div>

                <div class="form-group col-md-2">
                    <label>Estado</label>
                    <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-control">
                        <asp:ListItem Value="">-- Todos --</asp:ListItem>
                        <asp:ListItem Value="0">Preradicado</asp:ListItem>
                        <asp:ListItem Value="1">Firma del empleador</asp:ListItem>
                        <asp:ListItem Value="2">Firma del afiliado</asp:ListItem>
                        <asp:ListItem Value="3">Radicado</asp:ListItem>
                        <asp:ListItem Value="4">En proceso</asp:ListItem>
                        <asp:ListItem Value="5">Finalizado</asp:ListItem>
                        <asp:ListItem Value="6">Rechazado</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="form-group col-md-2">
                    <label>Asesor</label>
                    <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="form-control">
                        <asp:ListItem Value="">-- Todos --</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="form-group col-md-2">
                    <label>Tipo Documento</label>
                    <asp:DropDownList ID="ddlTipoDoc" runat="server" CssClass="form-control">
                        <asp:ListItem Value="">-- Todos --</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="form-group col-md-2">
                    <label>Buscar</label>
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="No.Formulario / Documento"></asp:TextBox>
                </div>
            </div>

            <div class="form-row">
                <div class="col">
                    <asp:Button ID="btnAplicarFiltro" runat="server" CssClass="btn btn-primary btn-sm" Text="Aplicar" OnClick="btnAplicarFiltro_Click" />
                    <asp:Button ID="btnLimpiar" runat="server" CssClass="btn btn-secondary btn-sm ml-2" Text="Limpiar" OnClick="btnLimpiar_Click" />
                </div>
            </div>
        </div>
    </div>
</div>--%>
     <uc2:MessageAlert ID="MessageAlert1" runat="server" />
    <div class="card card-primary">
        <div class="card-header">
            <h3 class="card-title">
                <i class="fas fa-filter"></i>
                Filtro de Búsqueda</h3>
            <div class="card-tools">
                <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                    <i class="fas fa-minus"></i>
                </button>
            </div>
        </div>
        <div class="card-body">
            <div class="row">
                <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label">Estado</label>
                        <asp:DropDownList ID="drpEstadoFormulario" runat="server" CssClass="form-control">
                            <asp:ListItem Value="-1">Sin Pre-radicar</asp:ListItem>
                            <asp:ListItem Value="0">Pre-Radicado</asp:ListItem>                           
                            <asp:ListItem Value="3">Radicado</asp:ListItem>                          
                            <asp:ListItem Value="5">Devolución</asp:ListItem>
                            <asp:ListItem Value="6">Rechazado</asp:ListItem>
                            <asp:ListItem Text="Todos" Value="-2" Selected="True"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="col-md-2 col-lg-2">
                    <label class="control-label labelNew">F. Registro Inicial</label>
                    <div class="input-group">
                        <div class="input-group-prepend">
                            <span class="input-group-text">
                                <i class="far fa-calendar-alt"></i>
                            </span>
                        </div>
                        <asp:TextBox ID="txtRadicacionIni" runat="server" CssClass="form-control" ToolTip="dd/MM/YYYY" placeholder="dd/mm/aaaa" AutoComplete="off" MaxLength="10" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>

                    </div>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="txtRadicacionIni" ToolTip="Fecha Incorrecta"
                        Display="Dynamic" EnableClientScript="true" runat="server"
                        ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                        SetFocusOnError="true" CssClass="input-sm text-red"> * </asp:RegularExpressionValidator>

                </div>
                <div class="col-md-2 col-lg-2">
                    <label class="control-label labelNew">F. Registro Final</label>
                    <div class="input-group">
                        <div class="input-group-prepend">
                            <span class="input-group-text">
                                <i class="far fa-calendar-alt"></i>
                            </span>
                        </div>
                        <asp:TextBox ID="txtRadicacion" runat="server" placeholder="dd/MM/yyyy" CssClass="form-control" ToolTip="dd/MM/YYYY" AutoComplete="off" MaxLength="10" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>
                    </div>
                    <asp:RegularExpressionValidator ID="DateValidator" ControlToValidate="txtRadicacion" ToolTip="Fecha Incorrecta"
                        Display="Dynamic" EnableClientScript="true" runat="server"
                        ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                        SetFocusOnError="true" CssClass="input-sm text-red"> * </asp:RegularExpressionValidator>

                </div>
                <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label">Tipo documento</label>
                        <asp:DropDownList ID="drpTipoDocumentoFiltro" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="col-md-4 col-lg-4">
                    <label class="control-label labelNew">Buscar</label>
                    <asp:TextBox ID="txtNoFormulario" runat="server" CssClass="form-control" placeholder="No.Documento / No.Formulario" AutoComplete="off"></asp:TextBox>
                </div>
            </div>
            <div class="row" runat="server" id="rwAsesor" visible="false">
                <div class="col-md-6 col-lg-6">
                    <div style="display: none;">
                        <asp:TextBox ID="IdAsesor" runat="server"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label class="control-label">Asesor</label><%--<span class="text-red">*</span>--%>
                        <asp:TextBox ID="txtAsesor" runat="server" CssClass="form-control" placeholder="Código / Nombre asesor" Autocomplete="off"></asp:TextBox>
                    </div>
                </div>
            </div>
        </div>
        <div class="card-footer">
            <asp:Button ID="btnConsultar" runat="server" Text="Consultar"
                ValidationGroup="consulta" CssClass="btn btn-primary" OnClick="btnConsultar_Click" />
        </div>
    </div>


    <%--Grilla formularios registardos--%>
   
    <div class="card card-info card-outline">
        <div class="card-header">
            <h3 class="card-title">
                <i class="fas fa-edit"></i>Filtro de Busqueda</h3>           
            &nbsp;<asp:Label ID="lblCantidad" runat="server" Text="" CssClass="badge badge-warning"></asp:Label>
            <div class=" card-tools pull-right">
                <asp:Button ID="btnDescargar" runat="server" Text="Descargar" CausesValidation="false" CssClass="btn btn-danger btn-sm" OnClick="btnDescargar_Click" />
            </div>
        </div>

        <div class="card-body">
            <div class="row">
                <div class="col-md-12 col-lg-12">
                    <asp:GridView ID="grProduccionAFE" runat="server" GridLines="None"
                        Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="10" AllowPaging="True"
                        AutoGenerateColumns="False" EmptyDataText="No hay datos para el rango seleccionado"
                        OnRowDataBound="grProduccionAFE_RowDataBound" OnRowCommand="grProduccionAFE_RowCommand" OnPageIndexChanging="grProduccionAFE_PageIndexChanging">
                        <Columns>
                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <asp:Label ID="lblEstado" runat="server" Text='<%# Eval("NombreEstado") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%-- <asp:BoundField DataField="IdProduccion" HeaderText="No.Radicación" />--%>
                            <asp:TemplateField HeaderText="No. Radicado">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkIdProduccion" runat="server" Text='<%# Eval("IdProduccion") %>' CausesValidation="false" CssClass="text text-black"
                                        CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="Seleccionar"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="NoFormulario" HeaderText="No. Formulario" />
                            <asp:BoundField DataField="TipoAfiliacion" HeaderText="Tipo Afiliación" />
                            <asp:BoundField DataField="TipoDocumento" HeaderText="Tipo" />
                            <asp:BoundField DataField="BeneficiarioId" HeaderText="Documento Cotizante" />
                            <asp:BoundField DataField="FechaRegistro" HeaderText="Fecha Registro" DataFormatString="{0:dd/MM/yyyy HH:mm:ss}" />
                            <asp:BoundField DataField="Asesor" HeaderText="Asesor" />
                            <asp:BoundField DataField="DetalleFirma" HeaderText="Firmas Faltantes" />
                            <asp:TemplateField HeaderText="Imagen">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkVerDocumentos" runat="server"
                                        CssClass="btn btn-sm btn-link text-primary"
                                        CommandArgument='<%# Eval("RutaFormulario") %>'
                                        OnClientClick='<%# "mostrarDocumento(\"" + Eval("RutaFormulario") + "\"); return false;" %>'>
                                        <i class="fas fa-search"></i> Ver
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <HeaderStyle CssClass="bg-dark" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
    
    <%--Grilla grupo familiar registrado--%>
    <div class="card card-green card-outline">
        <div class="card-header">
            <h3 class="card-title">
                <i class="fas fa-user-friends"></i>Grupo Familiar</h3>
        </div>

        <div class="card-body">
            <div class="row">
                <div class="col-md-12 col-lg-12">
                    <asp:GridView ID="grGrupoFamiliar" runat="server" GridLines="None"
                        Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm"
                        PageSize="10" AllowPaging="True" EmptyDataText="No hay datos para el rango seleccionado"
                        AutoGenerateColumns="False">
                        <Columns>

                            <asp:BoundField DataField="Parentesco" HeaderText="Parentesco" />
                            <asp:BoundField DataField="BeneficiarioId" HeaderText="No.Documento Beneficiario" />
                            <asp:BoundField DataField="TipoDocumento" HeaderText="Tipo" />
                            <asp:BoundField DataField="Nombre1" HeaderText="Primer Nombre" />
                            <asp:BoundField DataField="Nombre2" HeaderText="Segundo Nombre" />
                            <asp:BoundField DataField="Apellido1" HeaderText="Primer Apellido" />
                            <asp:BoundField DataField="Apellido2" HeaderText="Segundo Apellido" />

                            <asp:BoundField DataField="FechaNacimiento" HeaderText="Fecha Nacimiento" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Correo" HeaderText="Correo" />
                            <asp:TemplateField HeaderText="Documentos">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkVerDocumentos2" runat="server"
                                        CssClass="btn btn-sm btn-link text-primary"
                                        CommandArgument='<%# Eval("RutaArchivos") %>'
                                        OnClientClick='<%# "mostrarDocumento2(\"" + Eval("RutaArchivos") + "\"); return false;" %>'>
                                        <i class="fas fa-search"></i> Ver
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <HeaderStyle CssClass="bg-green" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <div class="modal fade" id="modalDocs" tabindex="-1" role="dialog" aria-labelledby="modalDocsLabel" aria-hidden="true">
        <div class="modal-dialog modal-xl modal-dialog-scrollable" role="document">
            <div class="modal-content border-0 shadow-lg rounded-lg">
                <div class="modal-header bg-info text-white">
                    <h5 class="modal-title" id="modalDocsLabel">Formulario</h5>
                    <button type="button" class="close text-white" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body" id="contenedorVistaDocs" style="max-height: 80vh; overflow-y: auto;">
                    <!-- Aquí se cargan los iframes -->
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function mostrarDocumento(rutas) {
            let contenedor = document.getElementById("contenedorVistaDocs");
            contenedor.innerHTML = "";

            if (!rutas) {
                contenedor.innerHTML = "<p class='text-danger'>No hay documentos disponibles.</p>";
                $('#modalDocs').modal('show');
                return;
            }

            let archivos = rutas.split('|');

            archivos.forEach(function (ruta, index) {
                let ext = ruta.split('.').pop().toLowerCase();
                let nombreReal = ruta.split('/').pop();

                if (ext === "pdf") {
                    contenedor.innerHTML += `
                    <div class="mb-4 border p-3 rounded bg-light shadow-sm">
                        <h6 class="text-primary"><i class="far fa-file"></i> ${nombreReal}</h6>
                        <iframe src="${ruta}" width="100%" height="500px" frameborder="0" class="border rounded"></iframe>
                    </div>`;
                } else {
                    contenedor.innerHTML += `
                    <div class="alert alert-warning">
                        El archivo <strong>${nombreReal}</strong> no es compatible para vista previa.
                    </div>`;
                }
            });

            $('#modalDocs').modal('show');
        }
    </script>

    <script type="text/javascript">
    // --- INYECTAR desde server (ejemplo WebForms)
    // Asegúrate de importar System.Configuration en tu code-behind si lo necesitas.
        var pdfBaseUrl = '<%= HttpUtility.JavaScriptStringEncode(System.Configuration.ConfigurationManager.AppSettings["DocsExterna"] ?? "") %>/Img/AFE';
    // Si prefieres asignarla manualmente:
    // var pdfBaseUrl = 'http://dominio.com';

    function mostrarDocumento2(rutas) {
        var contenedor = document.getElementById("contenedorVistaDocs");
        contenedor.innerHTML = "";

        if (!rutas) {
            contenedor.innerHTML = "<p class='text-danger'>No hay documentos disponibles.</p>";
            $('#modalDocs').modal('show');
            return;
        }

        // Normalizar base (quitar slash final)
        var base = (typeof pdfBaseUrl !== 'undefined' && pdfBaseUrl) ? pdfBaseUrl.replace(/\/+$/, '') : '';

        var archivos = rutas.split('|');

        archivos.forEach(function (rutaRaw, index) {
            var ruta = (rutaRaw || '').trim();
            if (!ruta) return;

            // Reemplazar backslashes por slashes por si vienen rutas Windows
            ruta = ruta.replace(/\\+/g, '/');

            // Construir URL final: si ya tiene esquema, usarla; si no, concatenar base
            var finalUrl = ruta;
            if (!/^https?:\/\//i.test(ruta)) {
                // quitar slashes iniciales para evitar doble //
                var rSinSlash = ruta.replace(/^\/+/, '');
                finalUrl = base ? (base + '/' + rSinSlash) : rSinSlash;
            }

            // Intentar encode de la URL (no encodeURIComponent todo, usamos encodeURI)
            try {
                finalUrl = encodeURI(finalUrl);
            } catch (ex) {
                // si falla, dejamos la original
            }

            // Obtener extensión y nombre (seguro)
            var parts = finalUrl.split('/');
            var nombreReal = parts[parts.length - 1] || 'archivo';
            var ext = (nombreReal.split('.').pop() || '').toLowerCase();

            if (ext === 'pdf') {
                // Crear DOM de forma segura (evita inyección)
                var box = document.createElement('div');
                box.className = 'mb-4 border p-3 rounded bg-light shadow-sm';

                var h6 = document.createElement('h6');
                h6.className = 'text-primary';
                var icon = document.createElement('i');
                icon.className = 'far fa-file';
                h6.appendChild(icon);
                h6.appendChild(document.createTextNode(' ' + nombreReal));
                box.appendChild(h6);

                var iframe = document.createElement('iframe');
                iframe.setAttribute('src', finalUrl);
                iframe.setAttribute('width', '100%');
                iframe.setAttribute('height', '500px');
                iframe.setAttribute('frameborder', '0');
                iframe.className = 'border rounded';
                box.appendChild(iframe);

                contenedor.appendChild(box);
            } else {
                var warn = document.createElement('div');
                warn.className = 'alert alert-warning';
                warn.innerHTML = 'El archivo <strong>' + escapeHtml(nombreReal) + '</strong> no es compatible para vista previa.';
                contenedor.appendChild(warn);
            }
        });

        $('#modalDocs').modal('show');
    }

    // Pequeña utilidad para escapar texto en HTML (para mostrar nombres en mensajes)
    function escapeHtml(text) {
        var map = {
            '&': '&amp;',
            '<': '&lt;',
            '>': '&gt;',
            '"': '&quot;',
            "'": '&#039;'
        };
        return String(text).replace(/[&<>"']/g, function (m) { return map[m]; });
    }
    </script>

    <%--Official1 o funcionario1--%>
    <script type="text/javascript">
        $("#<%=txtAsesor.ClientID%>").autocomplete({
            source: function (request, response) {
                /*Aquí se configura el origen de datos*/
                $.ajax({
                    type: 'POST',
                    //url: "../Pages/viewformafe.aspx/BuscarAsesor",
                    url: "<%=Page.ResolveUrl("~/Pages/viewformafe.aspx/BuscarAsesor")%>",
                    data: "{textoBuscar: '" + request.term + "'}",
                    dataType: "json",
                    contentType: 'application/json',
                    async: false,
                    success: function (result) {
                        response($.parseJSON(result.d));
                    }
                });
            },
            search: function () {
                /*Este evento sucede mientras se escribe algo en el TextBox*/
                // Condicionar a menos 3 
                // caracteres en la búsqueda
                var term = this.value;
                if (term.length < 3) {
                    return false;
                }
                $("#<%=IdAsesor.ClientID%>").val('');
            },
            focus: function () {
                /*Este evento sucede cuando el TextBox obtiene el foco*/
                // Evitar que el valor se inserte cuando 
                // el TextBox obtenga el foco
                return false;
            },
            select: function (event, ui) {
                /*Este evento sucede cuando se selecciona uno de los resultados*/
                // Asignar el valor al TextBox
                this.value = ui.item.value;
                // Mostrar el ID
                $("#<%=IdAsesor.ClientID%>").val(ui.item.id);
                $("#<%=txtAsesor.ClientID%>").val(ui.item.value);
                return false;
            }
        });
    </script>
