<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ctrGrupoFamiliar.ascx.cs" Inherits="controls_AFE_ctrGrupoFamiliar" %>
<%--<%@ Register Src="ctrDatosBasicos.ascx" TagName="ctrDatosBasicos" TagPrefix="uc1" %>--%>
<%@ Register Src="ctrContacto.ascx" TagName="ctrContacto" TagPrefix="uc2" %>


<%--Captura de Campos--%>
<asp:Panel ID="pnlGFBeneficiarios" runat="server" Visible="false">
    <div class="col-md-12 col-lg-12">    
        <div class="row">
            <div class="col-md-12">
                <div class="card card-dark">
                    <div class="card-header">
                        <h3 class="card-title text-bold">
                            <i class="fas fa-users"></i> DATOS BÁSICOS </h3>                               
                    </div>
                    <div class="card-body">
                        <%--<asp:Panel ID="pnlNombresBeneficiario" runat="server">--%>
                        
                        <asp:TextBox ID="txtIdTipoDocumento" runat="server" CssClass="" Visible="false"></asp:TextBox>
                        <asp:TextBox ID="txtIdTipoParentesco" runat="server" CssClass="" Visible="false"></asp:TextBox>
                        <asp:TextBox ID="txtUpc" runat="server" CssClass="" Visible="false"></asp:TextBox>
                        <asp:TextBox ID="txtValorUpc" runat="server" CssClass="" Visible="false"></asp:TextBox>
                        <asp:TextBox ID="txtIdCategoria" runat="server" CssClass="" Visible="false"></asp:TextBox>

                        <div class="row">
                            <div class="col-md-3 col-lg-3">
                                <div class="form-group">
                                    <label class="control-label">Tipo Documento</label>
                                    <asp:TextBox ID="txtTipoDocumentoOk" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-md-2 col-lg-2">
                                <label class="control-label">No.Documento</label>
                                <asp:TextBox ID="txtNoDocumentoOk" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                            </div>
                            <div class="col-md-3 col-lg-3">
                                <div class="form-group">
                                    <label class="control-label">Parentesco</label>
                                    <asp:TextBox ID="txtParentescoOk" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-2 col-lg-2">
                                <label class="control-label">Fecha Nacimiento </label>
                                <div class="input-group">
                                    <div class="input-group-prepend">
                                        <span class="input-group-text">
                                            <i class="far fa-calendar-alt"></i>
                                        </span>
                                    </div>
                                    <asp:TextBox ID="txtFechaNacimientoOk" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                </div>

                            </div>
                            <div class="col-md-2 col-lg-2" id ="rwFIConvivencia" runat="server" visible="false">
                                <label class="control-label">F. Inicio convivencia </label>
                                <div class="input-group">
                                    <div class="input-group-prepend">
                                        <span class="input-group-text">
                                            <i class="far fa-calendar-alt"></i>
                                        </span>
                                    </div>
                                    <asp:TextBox ID="txtFInicioConvivencia" runat="server" CssClass="form-control" placeholder="dd/mm/aaaa" MaxLength="10" AutoComplete="Off" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>
                                </div>
                            </div>
                           <%-- <div class="col-md-3 col-lg-3 align-items-center">
                                <br />
                                <asp:Image ID="imgCheck" runat="server" ImageUrl="~/dist/img/check.png" Width="32" />
                            </div>--%>
                        </div>

                        <div class="row">
                            <div class="col-md-2 col-lg-2">
                                <label class="control-label">P.Apellido</label>
                                <asp:TextBox ID="txtPApellido" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Benef" Display="Dynamic" CssClass="text-red"
                                    ErrorMessage="Primer apellido vacio" ControlToValidate="txtPApellido"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-2 col-lg-2">
                                <label class="control-label">S.Apellido</label>
                                <asp:TextBox ID="txtSApellido" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off"></asp:TextBox>

                            </div>
                            <div class="col-md-2 col-lg-2">
                                <label class="control-label">P.Nombre</label>
                                <asp:TextBox ID="txtPNombre" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ValidationGroup="Benef" runat="server" Display="Dynamic" CssClass="text-red" 
                                    ErrorMessage="Primer nombre vacio" ControlToValidate="txtPNombre"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-2 col-lg-2">
                                <div class="form-group">
                                    <label class="control-label">S.Nombre</label>
                                    <asp:TextBox ID="txtSNombre" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-2 col-lg-2">
                                <div class="form-group">
                                    <label class="control-label">Sexo Biológico</label>
                                    <asp:DropDownList ID="drpSexo" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="1.F" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="2.M" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-2 col-lg-2">
                                <div class="form-group">
                                    <label class="control-label">Sexo Identificación</label>
                                    <asp:DropDownList ID="drpSexoIdenti" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpSexoIdenti_SelectedIndexChanged">
                                        <asp:ListItem Text="1.Femenino" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="2.Masculino" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="3.Transgenero" Value="3"></asp:ListItem>
                                        <asp:ListItem Text="4.No Binario" Value="4"></asp:ListItem>
                                        <asp:ListItem Text="5.Otro" Value="5"></asp:ListItem>
                                        <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-2 col-lg-2" id ="rwtextSexo" runat="server" visible="false">
                                <div class="form-group">
                                    <label class="control-label">Sexo otro</label>                                        
                                    <asp:TextBox ID="txtSexoIndent" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator31" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                        ErrorMessage="Sexo otro" ControlToValidate="txtSexoIndent"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="col-md-2 col-lg-2">
                                <label class="control-label">País (Nacimiento)</label>
                                <asp:DropDownList ID="drpPais" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpPais_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-2 col-lg-2">
                                <label class="control-label">Nacionalidad</label>
                                <asp:DropDownList ID="drpNacionalidadCot" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-3 col-lg-3">
                                <div class="form-group">
                                    <label class="control-label">Departamento (Lugar Nacimiento)</label>
                                    <asp:DropDownList ID="drpDepartamentoLugar" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpDepartamentoLugar_SelectedIndexChanged">
                                    </asp:DropDownList>                    
                                </div>
                            </div>
                            <div class="col-md-3 col-lg-3">
                                <div class="form-group">
                                    <label class="control-label">Municipio (Lugar Nacimiento)</label>
                                    <asp:DropDownList ID="drpMunicipioLugar" runat="server" CssClass="form-control">
                                    </asp:DropDownList>                    
                                </div>
                            </div>                 
                        </div>
                        <div class="row">
                            <div class="col-md-12 col-lg-12">
                                <fieldset class="info-box1">
                                    <%--<legend class="sr-only">Confirmar replicar datos</legend>--%>
                                    <div class="question">
                                        <%--¿Quiere replicar los datos de contacto del cotizante al beneficiario?--%>
                                        ¿Desea actualizar los datos de contacto para el beneficiario?,
                                        En caso contrario se heredarán los del cotizante.
                                    </div>

                                    <div class="options">
                                        <asp:RadioButtonList ID="rblReplicar" runat="server" AutoPostBack="true"
                                            RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            CssClass="replicar-list" OnSelectedIndexChanged="rblReplicar_SelectedIndexChanged">
                                            <asp:ListItem Text="SI" Value="Si" />
                                            <asp:ListItem Text="NO" Value="No"/>
                                        </asp:RadioButtonList>
                                    </div>
                                </fieldset>
                            </div>
                        </div>
                        <hr />
                        <asp:Literal ID="litError" runat="server" />
                        
                        <asp:Panel ID="pnlContacto" runat="server" Visible="false">                            
                            <uc2:ctrContacto ID="ctrContacto1" runat="server" />
                        </asp:Panel>
                        
                    </div>
                    <div class="card-footer text-right">
                        <asp:Button ID="btnAgregar" runat="server" Text="Agregar al Grupo Familiar"
                            ValidationGroup="Benef" CssClass="btn btn-dark btn-block" OnClick="btnAgregar_Click" />
                    </div>
                </div>
            </div>
        </div>    
    </div>
</asp:Panel>

<%--Grilla--%>
<asp:Panel ID="pnlGrupoFamiliar" runat="server" Visible="false">  
    <div class="col-md-12 col-lg-12 mt-2">
    <div class="card card-primary">
        <div class="card-header">
            <h3 class="card-title text-bold">
                <i class="fas fa-users"></i> GRUPO FAMILIAR </h3>
        </div>
        <div class="card-body">
            <div class="row table-responsive">
                <asp:GridView ID="grBeneficiarios" runat="server" GridLines="None"
                    Width="100%" CssClass="table table-bordered" PageSize="10" AllowPaging="True" AutoGenerateColumns="False" OnRowCommand="grBeneficiarios_RowCommand" OnRowCreated="grBeneficiarios_RowCreated">
                    <Columns>
                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <asp:Button ID="btnEditar" runat="server" Text="Editar" CssClass="btn btn-dark btn-sm"
                                    CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="Editar" />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <asp:LinkButton  ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger btn-sm"
                                    OnClientClick="return confirm('Desea Eliminar el registro?')" 
                                    CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" 
                                    CommandName="Eliminar" />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="BeneficiarioId" HeaderText="No.Documento" />
                        <asp:BoundField DataField="NombreBeneficiarioTipoId" HeaderText="Tipo Documento" />
                        <asp:BoundField DataField="NombreCompleto" HeaderText="Nombres" />
                        <asp:BoundField DataField="ApellidoCompleto" HeaderText="Apellidos" />
                        <asp:BoundField DataField="FechaNacimiento" HeaderText="F.Nacimiento" />
                        <asp:BoundField DataField="Parentesco" HeaderText="Parentesco" />
                        <%--<asp:BoundField DataField="FechaNacimiento" HeaderText="F.Nacimiento" />--%>
                        <asp:TemplateField HeaderText="Documentos">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkVerDocumentos" runat="server"
                                    CssClass="btn btn-sm btn-link text-primary"
                                    CommandArgument='<%# Eval("RutaArchivos") %>'
                                    OnClientClick='<%# "mostrarDocumento(\"" + Eval("RutaArchivos") + "\"); return false;" %>'>
                            <i class="fas fa-file-pdf"></i> Ver
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="BeneficiarioTipoId" HeaderText="BeneficiarioTipoId" />

                    </Columns>
                    <HeaderStyle CssClass="bg-info" />
                </asp:GridView>
            </div>
        </div>
        
    </div>
</div>
</asp:Panel>

<div class="modal fade" id="modalDocs" tabindex="-1" role="dialog" aria-labelledby="modalDocsLabel" aria-hidden="true">
        <div class="modal-dialog modal-xl modal-dialog-scrollable" role="document">
            <div class="modal-content border-0 shadow-lg rounded-lg">
                <div class="modal-header bg-primary text-white">
                    <h5 class="modal-title" id="modalDocsLabel">Documentos del Beneficiario</h5>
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


