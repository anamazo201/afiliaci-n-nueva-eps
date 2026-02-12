<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="sat.aspx.cs" Inherits="master_Default" %>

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
          <div class="col-sm-6">
            <h1>PreRadicación: <b> SAT </b></h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>

    <uc1:Message ID="Message1" runat="server" />
    <uc2:MessageAlert ID="MessageAlert1" runat="server" />

    <div class="card card-blue  card-outline">
        <div class="card-header">
            <h3 class="card-title">
            <i class="fas fa-edit"></i>
                Datos de Ingreso</h3>
            <div class="card-tools">
                <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                    <i class="fas fa-minus"></i>
                </button>
            </div>
        </div>
        <div class="card-body">
            <div class="row">
                 <div class="col-md-2 col-lg-2" id="rwCotizante" runat="server">
                    <div class="form-group">
                        <label class="control-label"> Tipo Cotizante</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpTipoCotizante" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpTipoCotizante_SelectedIndexChanged" AutoPostBack="true">   
                            <asp:ListItem Text="Independiente" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Pensionado" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Dependiente" Value="3"></asp:ListItem>
                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" CssClass="text-red text-xs" InitialValue="-1" ValidationGroup="Registro"
                            ErrorMessage="Tipo cotizante vacio" ControlToValidate="drpTipoCotizante" ></asp:RequiredFieldValidator>
                    </div>
                </div>   
                <div class="col-md-2 col-lg-2">
                    <label class="control-label"> Transacción SAT </label><span class="text-red">*</span>
                    <asp:DropDownList ID="drpTransaccionSAT" runat="server" CssClass="form-control"> 
                        <asp:ListItem Text="03" Value="03"></asp:ListItem>
                        <asp:ListItem Text="14" Value="14"></asp:ListItem>
                        <asp:ListItem Text="63" Value="63"></asp:ListItem>
                        <asp:ListItem Text="67" Value="67"></asp:ListItem>
                        <asp:ListItem Text="69" Value="69"></asp:ListItem>
                        <asp:ListItem Text="71" Value="71"></asp:ListItem>
                        <asp:ListItem Text="74" Value="74"></asp:ListItem>
                        <asp:ListItem Text="..." Value="-1" Selected="True"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                        ErrorMessage="Transacción SAT vacia" ControlToValidate="drpTransaccionSAT" ></asp:RequiredFieldValidator>
                </div>

                <div class="col-md-2 col-lg-2">
                    <label class="control-label labelNew">Fecha Trans. SAT </label><span class="text-red">*</span>                        
                    &nbsp;<div class="input-group">
                        <div class="input-group-prepend">
                          <span class="input-group-text">
                            <i class="far fa-calendar-alt"></i>
                          </span>
                        </div>
                        <asp:TextBox ID="txtFTransaccionSAT" runat="server" CssClass="form-control" MaxLength="10" AutoComplete="Off"  onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>
                    </div>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Fecha vacia" ControlToValidate="txtFTransaccionSAT" ></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="DateValidator" ControlToValidate="txtFTransaccionSAT" ToolTip="Fecha Incorrecta"
                                Display="Dynamic" EnableClientScript="true" runat="server" ErrorMessage="Fecha Incorrecta" 
                                ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                                SetFocusOnError="true" CssClass="text-red text-xs"> </asp:RegularExpressionValidator>
                </div>
               <div class="col-md-2 col-lg-2">
                    <label class="control-label"> No.Consecutivo</label><span class="text-red">*</span>                     
                        <asp:TextBox ID="txtNoConsecutivo" runat="server" CssClass="form-control" AutoComplete="off" onkeypress="ValorNum();" MaxLength="9"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="No. consecutivo vacio" ControlToValidate="txtNoConsecutivo" ></asp:RequiredFieldValidator>
                 
                </div>
                <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label"> Tipo documento Afil.</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpTipoDocumento" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Tipo Documento Afil. vacio" ControlToValidate="drpTipoDocumento" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                 <div class="col-md-2 col-lg-2">
                    <label class="control-label"> No.Documento Afil.</label><span class="text-red">*</span>                     
                        <asp:TextBox ID="txtNoDocumento" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumento" ></asp:RequiredFieldValidator>
                 </div>
            </div>
            <div class="row"> 
                <div class="col-md-2 col-lg-2" id="rwTEmpleador" runat="server">
                    <div class="form-group">
                        <label class="control-label"> Tipo Doc. empleador</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpTpoDocEmpleador" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Tipo Doc.empleador vacio" ControlToValidate="drpTpoDocEmpleador" ></asp:RequiredFieldValidator>
                    </div>
                </div>  
                <div class="col-md-2 col-lg-2" id="rwDocEmpleador" runat="server">
                    <label class="control-label"> No.Doc. empleador </label><span class="text-red">*</span>
                    <asp:TextBox ID="txtDocEmpleador" runat="server" CssClass="form-control" AutoComplete="off" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="No. Documento vacio." ControlToValidate="txtDocEmpleador" ></asp:RequiredFieldValidator>
                </div>   
                 <div class="col-md-2 col-lg-2">
                    <label class="control-label"> Cantidad Benef. </label>                    
                    <asp:TextBox ID="txtCantBeneficiarios" runat="server" placeholder="No. de Beneficiarios" CssClass="form-control" AutoComplete="off" onkeypress="ValorNum();" MaxLength="1" ToolTip="Cantidad de 0 a 6 Beneficiarios"></asp:TextBox>
                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Cantidad vacio" ControlToValidate="txtCantBeneficiarios" ></asp:RequiredFieldValidator>--%>
                </div>  
                 <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> Departamento</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpDepartamento" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpDepartamento_SelectedIndexChanged">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="No. Documento vacio" ControlToValidate="drpDepartamento" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> Municipio</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpMunicipio" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpMunicipio_SelectedIndexChanged">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Municipio vacio" ControlToValidate="drpMunicipio" ></asp:RequiredFieldValidator>
                    </div>
                </div>
       
             </div>
            <div class="row">
                <div class="col-md-4 col-lg-4">
                    <div class="form-group">
                        <label class="control-label"> Dirección</label><span class="text-red">*</span>
                        <asp:TextBox ID="txtLuis" runat="server" CssClass="form-control text-bold text-blue" AutoComplete="off" onpaste="return false;" oncopy="return false;" onkeypress="Direccion();"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" CssClass="text-red text-xs" Display="Dynamic" ToolTip="Campo requerido" ValidationGroup="Registro"
                            ErrorMessage="Dirección vacia" ControlToValidate="txtLuis"></asp:RequiredFieldValidator>          
                    </div>
                </div>
                <div class="col-md-4 col-lg-4">
                    <div class="form-group">
                        <label class="control-label"> IPS</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpIps" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-red text-xs" InitialValue="-1" ValidationGroup="Registro"
                            ErrorMessage="Ips vacia" ControlToValidate="drpIps" ></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-md-4 col-lg-4" id="rwOcupacion" runat="server">
                    <div style="display: none;">
                        <asp:TextBox ID="IdOcupacion" runat="server"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label class="control-label"> Ocupación</label><span class="text-red">*</span>
                        <%--<asp:DropDownList ID="drpOcupacion" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>--%>
                        <div class="input-group input-group">
                            <div class="input-group-prepend">
                                <span class="input-group-text">
                                    <i class="fa fa-search fa-fw"></i>
                                </span>
                            </div>
                            <asp:TextBox ID="txtOcupacion" runat="server" CssClass="form-control" placeholder="Ocupación" Autocomplete="off"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" CssClass="text-red text-xs" Display="Dynamic" ToolTip="Campo requerido" ValidationGroup="Registro"
                                ErrorMessage="Ocupación vacia" ControlToValidate="txtOcupacion"></asp:RequiredFieldValidator>
                        </div>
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
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" Display="Dynamic" InitialValue="-1" ValidationGroup="Registro" CssClass="text-red text-xs" 
                                ErrorMessage="Tipo Documento vacio" ControlToValidate="drpTipoDocumentoConf" ></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="CompareValidator1" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Tipo Doc. diferentes" ControlToCompare="drpTipoDocumento" ControlToValidate="drpTipoDocumentoConf"></asp:CompareValidator>
                        </div>
                       <div class="form-group">
                            <label class="control-label"> No.Documento </label><span class="text-red">*</span>
                            <asp:TextBox ID="txtNoDocumentoConf" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" Display="Dynamic" ValidationGroup="Registro" CssClass="text-red text-xs" 
                                    ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumentoConf" ></asp:RequiredFieldValidator>
                           <asp:CompareValidator ID="CompareValidator2" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Documentos diferentes" ControlToCompare="txtNoDocumento" ControlToValidate="txtNoDocumentoConf"></asp:CompareValidator>
                        </div>
                       
                    
                        <div class="form-group" id="tDocEmpleadorConf" runat="server">
                            <label class="control-label"> Tipo Doc. Empleador</label><span class="text-red">*</span>
                            <asp:DropDownList ID="drpTipoDocEmpleadorConf" runat="server" CssClass="form-control">                                    
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" Display="Dynamic" ValidationGroup="Registro" InitialValue="-1" CssClass="text-red text-xs"
                                ErrorMessage="Tipo Documento empleador vacio" ControlToValidate="drpTipoDocEmpleadorConf" ></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="CompareValidator3" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Tipo Doc.Emp diferentes" ControlToCompare="drpTpoDocEmpleador" ControlToValidate="drpTipoDocEmpleadorConf"></asp:CompareValidator>
                        </div>
                    

                    <div class="form-group" id="NDocEmpleadorConf" runat="server">
                        <label class="control-label"> No.Doc. Empleador </label><span class="text-red">*</span>
                        <asp:TextBox ID="txtDocumentoEmpConf" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" Display="Dynamic" ValidationGroup="Registro" CssClass="text-red text-xs"
                                ErrorMessage="No. Documento empleador vacio." ControlToValidate="txtDocumentoEmpConf" ></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator4" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Documentos Emp. diferentes" ControlToCompare="txtDocEmpleador" ControlToValidate="txtDocumentoEmpConf"></asp:CompareValidator>
                    </div>
             
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cerrar</button>
                    <asp:Button ID="btnRegistrar" runat="server" Text="CONFIRMAR DATOS" 
                            ValidationGroup="Registro" CssClass="btn btn-success" OnClick="btnRegistrar_Click" />                                  
                </div>
            </div>
        </div>
   </div>

    <%--Official1 o funcionario1--%>
    <script type="text/javascript">
        $("#<%=txtOcupacion.ClientID%>").autocomplete({
            source: function (request, response) {
                /*Aquí se configura el origen de datos*/
                $.ajax({
                    type: 'POST',
                    url: "../Pages/sat.aspx/BuscarOcupacion",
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
                $("#<%=IdOcupacion.ClientID%>").val('');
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
                $("#<%=IdOcupacion.ClientID%>").val(ui.item.id);
                $("#<%=txtOcupacion.ClientID%>").val(ui.item.value);
                return false;
            }
        });
    </script>
</asp:Content>
