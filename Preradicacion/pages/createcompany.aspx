<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="createcompany.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../controls/Message.ascx" tagname="Message" tagprefix="uc1" %>
<%@ Register src="../controls/MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc2" %>

<%@ Register src="../controls/FiltroXTipoSolicitud.ascx" tagname="FiltroXTipoSolicitud" tagprefix="uc3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <link rel="stylesheet" href="//code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css" />
<script type="text/javascript" src="https://code.jquery.com/jquery-1.12.4.js"></script>
<script type="text/javascript" src="https://code.jquery.com/ui/1.12.1/jquery-ui.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-8">
            <h1>PreRadicación: <b> CREACIÓN DE EMPRESAS (RUAS) </b></h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>

    <uc1:Message ID="Message1" runat="server" />
    <uc2:MessageAlert ID="MessageAlert1" runat="server" />

    <div class="card card-warning card-outline">
        <div class="card-header">
            <h3 class="card-title">
            <i class="fas fa-edit"></i>
                Datos de Ingreso Empresa</h3>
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
                        <label class="control-label"> Tipo Doc. empleador</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpTipoDocumento" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Tipo vacio" ControlToValidate="drpTipoDocumento" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                 <div class="col-md-2 col-lg-2">
                    <label class="control-label"> No.Doc. empleador</label><span class="text-red">*</span>
                    <asp:TextBox ID="txtNoDocumento" runat="server" CssClass="form-control" AutoComplete="off" onkeypress="ValorNum();" OnTextChanged="txtNoDocumento_TextChanged" AutoPostBack="true"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumento" ></asp:RequiredFieldValidator>
                </div>

                <div class="col-md-1 col-lg-1">
                    <label class="control-label"> Digito V. </label><br />
                    <asp:TextBox ID="txtDigitoV" runat="server" CssClass="form-control" AutoComplete="off" Enabled="false"></asp:TextBox>
                    
                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="No. Documento vacio" ControlToValidate="lblDV" ></asp:RequiredFieldValidator>--%>
                </div>
                <div class="col-md-4 col-lg-4">
                    <label class="control-label"> Razón Social </label><span class="text-red">*</span>
                    <asp:TextBox ID="txtRazonSocial" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="No. Documento vacio" ControlToValidate="txtRazonSocial" ></asp:RequiredFieldValidator>
                </div>
                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> Departamento</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpDepartamento" runat="server" CssClass="form-control"    OnSelectedIndexChanged="drpDepartamento_SelectedIndexChanged" AutoPostBack="true">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Departamento vacio" ControlToValidate="drpDepartamento" ></asp:RequiredFieldValidator>
                    </div>
                </div>
            </div>
            <div class="row">                
                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> Municipio</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpMunicipio" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Municipio vacio" ControlToValidate="drpMunicipio" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-5 col-lg-5">
                    <div class="form-group">
                        <label class="control-label"> Dirección</label><span class="text-red">*</span>
                        <asp:TextBox ID="txtLuis" runat="server" CssClass="form-control text-bold text-blue" AutoComplete="off" onpaste="return false;" oncopy="return false;" onkeypress="Direccion();"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="Registro" CssClass="text-red text-xs" Display="Dynamic" ToolTip="Campo requerido"
                            ErrorMessage="Dirección vacia" ControlToValidate="txtLuis"> </asp:RequiredFieldValidator>          
                    </div>
                </div>
                <div class="col-md-2 col-lg-2">
                    <label class="control-label"> Teléfono fijo </label>
                    <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" AutoComplete="off" onkeypress="ValorNum();" onpaste="return false;" oncopy="return false;"></asp:TextBox>                    
                </div>

                <div class="col-md-2 col-lg-2">
                    <label class="control-label"> Celular </label><span class="text-red">*</span>
                    <asp:TextBox ID="txtCelular" runat="server" CssClass="form-control" AutoComplete="off" onkeypress="ValorNum();" onpaste="return false;" oncopy="return false;"></asp:TextBox>                    
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Registro" CssClass="text-red text-xs" Display="Dynamic" ToolTip="Campo requerido"
                            ErrorMessage="Celular vacio" ControlToValidate="txtCelular"> </asp:RequiredFieldValidator>          
                </div>                                
             </div>
            <div class="row">
                <div class="col-md-4 col-lg-4">
                    <div style="display: none;">
                        <asp:TextBox ID="IdActividad" runat="server"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label class="control-label"> Actividad Económica</label><span class="text-red">*</span>
                        <asp:TextBox ID="txtActividad" runat="server" CssClass="form-control" placeholder="Actividad Económica" Autocomplete="off"></asp:TextBox>                        
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Actividad vacia" ControlToValidate="txtActividad" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> ARL</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpArl" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="No. Documento vacio" ControlToValidate="drpArl" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-3 col-lg-3">
                    <label class="control-label"> Correo </label>          
                     <div class="input-group">
                        <div class="input-group-prepend">
                          <span class="input-group-text">
                            <i class="far fa-envelope fa-fw"></i>
                          </span>
                        </div>
                            <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" AutoComplete="off" placeholder="name@correo.com"></asp:TextBox>
                    </div>
                   <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator25" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Correo vacio" ControlToValidate="txtCorreo" ></asp:RequiredFieldValidator>--%>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ToolTip="Formato correo invalido"
                            ControlToValidate="txtCorreo" Display="Dynamic" ErrorMessage="Correo invalido" 
                            SetFocusOnError="True" CssClass="text-red text-xs"
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" > </asp:RegularExpressionValidator>
                </div>   
                                
                <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label"> Tipo Persona</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpTipoPersona" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Natural" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Jurídico" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Municipio vacio" ControlToValidate="drpTipoPersona" ></asp:RequiredFieldValidator>
                    </div>
                </div>                
            </div>
            <div class="row">
                <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label"> Tipo Empleador</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpTipoEmpleador" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Particular" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Oficial" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Municipio vacio" ControlToValidate="drpTipoEmpleador" ></asp:RequiredFieldValidator>
                    </div>
                </div> 
                <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label"> Clase Aportante</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpClaseAportante" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Independiente" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Grande" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Pequeño" Value="3"></asp:ListItem>
                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Municipio vacio" ControlToValidate="drpClaseAportante" ></asp:RequiredFieldValidator>
                    </div>
                </div> 
            </div>
             <div class="row">
                <div class="col-md-12 col-lg-12"> 
                    <div class="form-group">
                        <label class="control-label">Seleccionar archivo</label><span class="text-red">*</span>
                        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" />
                        <h5><small class="Sub-heading">Cargar Formulario y anexos en un archivo PDF (.pdf)</small></h5>
                    </div>
                </div>
            </div>
        </div>
        <div class="card-footer">
            <button type="button" class="btn btn-primary btn-block" data-toggle="modal" data-target="#myModal">REGISTRAR DATOS</button>
            <%--<asp:Button ID="btnRegistrar" runat="server" Text="Registrar" 
                ValidationGroup="Registro" CssClass="btn btn-success" OnClick="btnRegistrar_Click" />--%>           

        </div>
    </div>
    
    <uc3:FiltroXTipoSolicitud ID="FiltroXTipoSolicitud1" runat="server" />

    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" data-backdrop="static" aria-labelledby="myModalLabel"
        aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <%--<button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>--%>
                    <h2 class="modal-title text-bold" id="myModalLabel">
                      Confirmar Registro</h2>                      
                </div>
                <div class="modal-body">                    
                       <%-- <div class="col-md-2 col-lg-2">--%>
                        <div class="form-group">
                            <label class="control-label"> Tipo documento</label><span class="text-red"> *</span>
                            <asp:DropDownList ID="drpTipoDocumentoConf" runat="server" CssClass="form-control">                                    
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" Display="Dynamic" InitialValue="-1" ValidationGroup="Registro" CssClass="text-red text-xs" 
                                ErrorMessage="Tipo Documento vacio" ControlToValidate="drpTipoDocumentoConf" ></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="CompareValidator1" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Tipo Doc. diferentes" ControlToCompare="drpTipoDocumento" ControlToValidate="drpTipoDocumentoConf"></asp:CompareValidator>
                        </div>
                       <div class="form-group">
                            <label class="control-label"> No.Documento </label><span class="text-red">*</span>
                            <asp:TextBox ID="txtNoDocumentoConf" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" Display="Dynamic" ValidationGroup="Registro" CssClass="text-red text-xs" 
                                    ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumentoConf" ></asp:RequiredFieldValidator>
                           <asp:CompareValidator ID="CompareValidator2" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Documentos diferentes" ControlToCompare="txtNoDocumento" ControlToValidate="txtNoDocumentoConf"></asp:CompareValidator>
                        </div>                       
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cerrar</button>
                    <asp:Button ID="btnRegistrar" runat="server" Text="CONFIRMAR DATOS" 
                        ValidationGroup="Registro" CssClass="btn btn-success" OnClick="btnRegistrar_Click" />
                    <%--<asp:Button ID="Button1" runat="server" Text="CONFIRMAR DATOS" 
                            ValidationGroup="Registro" CssClass="btn btn-success" OnClick="btnRegistrar_Click" />  --%>                                
                </div>
            </div>
        </div>
   </div>

    <%--Official1 o funcionario1--%>
    <script type="text/javascript">
        $("#<%=txtActividad.ClientID%>").autocomplete({
            source: function (request, response) {
                /*Aquí se configura el origen de datos*/
                $.ajax({
                    type: 'POST',
                    url: "../Pages/createcompany.aspx/BuscarActividad",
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
                $("#<%=IdActividad.ClientID%>").val('');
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
                $("#<%=IdActividad.ClientID%>").val(ui.item.id);
                $("#<%=txtActividad.ClientID%>").val(ui.item.value);
                return false;
            }
        });
    </script>
</asp:Content>

