<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="reingreso.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../controls/Message.ascx" tagname="Message" tagprefix="uc1" %>
<%@ Register src="../controls/MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc2" %>

<%@ Register src="../controls/FiltroXTipoSolicitud.ascx" tagname="FiltroXTipoSolicitud" tagprefix="uc3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <link rel="stylesheet" href="//code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css" />
<script type="text/javascript" src="https://code.jquery.com/jquery-1.12.4.js"></script>
<script type="text/javascript" src="https://code.jquery.com/ui/1.12.1/jquery-ui.js"></script>

   <script type="text/javascript">
       function format1(input) {
           var num = input.value.replace(/\./g, '');
           if (!isNaN(num)) {
               num = num.toString().split('').reverse().join('').replace(/(?=\d*\.?)(\d{3})/g, '$1.');
               num = num.split('').reverse().join('').replace(/^[\.]/, '');
               input.value = num;
           }

           else {
               alert('Solo se permiten numeros');
               input.value = input.value.replace(/[^\d\.]*/g, '');
           }
       }

   </script>

    <script type="text/javascript">
        function Concatenar() {
            var cmbCombo = $('[id$=ddtUbicaciones] option:selected').val();
            var valor = $("input[id$=txtTexto]").val();
            //        var cmbLetras = $('[id$=ddtLetras] option:selected').text();
            var ddtCardinal2 = $('[id$=ddtCardinal2] option:selected').text();
            var txtNumero = $("input[id$=txtNumero]").val();
            //var ddtLetras1 = $('[id$=ddtLetras1] option:selected').text();
            var txtNumero1 = $("input[id$=txtNumero1]").val();
            var ddtCardinal = $('[id$=ddtCardinal] option:selected').text();
            var ddlUbicaciones1 = $('[id$=ddlUbicaciones1] option:selected').val();
            var txtNumero2 = $("input[id$=txtNumero2]").val();
            var ddlUbicaciones2 = $('[id$=ddlUbicaciones2] option:selected').val();
            var txtNumero3 = $("input[id$=txtNumero3]").val();
            var sResultado = document.getElementById("<%=txtLuis.ClientID %>");


                 if (valor == "") {
                     sResultado.value = cmbCombo + valor;
                 }
                 else {
                     sResultado.value = cmbCombo + " " + valor;
                 }

                 //    
                 //if (cmbLetras == "") {
                 if (ddtCardinal2 == "") {
                     sResultado.value = sResultado.value + "";
                 }
                 else {
                     sResultado.value = sResultado.value + " " + ddtCardinal2; //  cmbLetras;
                 }

                 //
                 if (txtNumero == "") {
                     sResultado.value = sResultado.value + txtNumero;
                 }
                 else {
                     sResultado.value = sResultado.value + " " + txtNumero;
                 }


                 //
                 //        if (ddtLetras1 == "") {
                 //            sResultado.value = (sResultado.value + "");
                 //        }
                 //        else {
                 //            sResultado.value = (sResultado.value + " " + ddtLetras1);
                 //        }

                 //
                 if (txtNumero1 == "") {
                     sResultado.value = (sResultado.value + txtNumero1);
                 }
                 else {
                     sResultado.value = (sResultado.value + " " + txtNumero1);
                 }

                 //
                 if (ddtCardinal == "") {
                     sResultado.value = (sResultado.value + "");
                 }
                 else {
                     sResultado.value = (sResultado.value + " " + ddtCardinal);
                 }

                 //
                 if (ddlUbicaciones1 == "") {
                     sResultado.value = (sResultado.value + "");
                 }
                 else {
                     sResultado.value = (sResultado.value + " " + ddlUbicaciones1);
                 }

                 //
                 if (txtNumero2 == "") {
                     sResultado.value = (sResultado.value + txtNumero2);
                 }
                 else {
                     sResultado.value = (sResultado.value + " " + txtNumero2);
                 }

                 //
                 if (ddlUbicaciones2 == "") {
                     sResultado.value = (sResultado.value + "");
                 }
                 else {
                     sResultado.value = (sResultado.value + " " + ddlUbicaciones2);
                 }

                 //
                 if (txtNumero3 == "") {
                     sResultado.value = (sResultado.value + txtNumero3);
                 }
                 else {
                     sResultado.value = (sResultado.value + " " + txtNumero3);
                 }
                 if (cmbCombo == "") {
                     alert('Para continuar selecione el campo Abreviatura1');
                     sResultado.value = "";
                 }
                 else {
                     sResultado.value = sResultado.value.toUpperCase();
            }
            
        }

       
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-6">
            <h1>PreRadicación: <b>REINGRESO</b>
                <%--<asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Button" />--%>
              </h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>

    <uc1:Message ID="Message1" runat="server" />
    <uc2:MessageAlert ID="MessageAlert1" runat="server" />

    <div class="card card-danger card-outline">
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
                 <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label"> Tipo documento</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpTipoDocumento" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Tipo vacio" ControlToValidate="drpTipoDocumento" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                 <div class="col-md-2 col-lg-2">
                    <label class="control-label"> No.Documento </label><span class="text-red">*</span>
                    <asp:TextBox ID="txtNoDocumento" runat="server" CssClass="form-control" AutoComplete="off" onpaste="return false;" oncopy="return false;" ></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumento" ></asp:RequiredFieldValidator>
                </div>

                <div class="col-md-2 col-lg-2">
                    <label class="control-label"> IBC</label> <span class="text-red">*</span>                   
                    <asp:TextBox ID="txtIBC" runat="server" CssClass="form-control" AutoComplete="off" onkeyup="format1(this)"  onkeypress="ValorNum();" onchange="format1(this)" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Cantidad vacio" ControlToValidate="txtIBC" ></asp:RequiredFieldValidator>
                </div>

                <div class="col-md-2 col-lg-2">
                    <label class="control-label labelNew">Fecha Ingreso
                      <%--  <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Button" CausesValidation="false" />--%>
                    </label><span class="text-red">*</span>
                        
                    &nbsp;<div class="input-group">
                        <div class="input-group-prepend">
                          <span class="input-group-text">
                            <i class="far fa-calendar-alt"></i>
                          </span>
                        </div>
                        <asp:TextBox ID="txtFIngreso" runat="server" CssClass="form-control" MaxLength="10" AutoComplete="Off"  onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>
                    </div>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Fecha vacia" ControlToValidate="txtFIngreso" ></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="DateValidator" ControlToValidate="txtFIngreso" ToolTip="Fecha Incorrecta"
                                Display="Dynamic" EnableClientScript="true" runat="server" ErrorMessage="Fecha Incorrecta" 
                                ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                                SetFocusOnError="true" CssClass="text-red text-xs"> </asp:RegularExpressionValidator>

                </div>

                <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label"> Tipo Cotizante</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpTipoCotizante" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpTipoCotizante_SelectedIndexChanged">   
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
                    <div class="form-group">
                        <label class="control-label"> Tipo Doc. aportante</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpTpoDocEmpleador" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" CssClass="text-red text-xs" InitialValue="-1" ValidationGroup="Registro"
                            ErrorMessage="Tipo Doc.aportante vacio" ControlToValidate="drpTpoDocEmpleador" ></asp:RequiredFieldValidator>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-2 col-lg-2">
                    <label class="control-label"> No.Doc. aportante </label><span class="text-red">*</span>
                    <asp:TextBox ID="txtDocEmpleador" runat="server" CssClass="form-control" AutoComplete="off" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="No. Documento vacio." ControlToValidate="txtDocEmpleador" ></asp:RequiredFieldValidator>
                </div> 
                <div class="col-md-6 col-lg-6">
                     <div style="display: none;">
                        <asp:TextBox ID="IdOcupacion" runat="server"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label class="control-label"> Ocupación o Cargo</label><span class="text-red">*</span>
                        <asp:TextBox ID="txtOcupacion" runat="server" CssClass="form-control" placeholder="Ocupación" Autocomplete="off"></asp:TextBox>
                        <%--<asp:DropDownList ID="drpOcupacion" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>--%>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Ocupación vacia" ControlToValidate="txtOcupacion" ></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-md-2 col-lg-2">
                    <label class="control-label"> Teléfono fijo </label>
                    <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" AutoComplete="off" MaxLength="10" onkeypress="ValorNum();" onpaste="return false;" oncopy="return false;"></asp:TextBox>                    
                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Teléfono vacio." ControlToValidate="txtTelefono" ></asp:RequiredFieldValidator>--%>
                </div>

                <div class="col-md-2 col-lg-2">
                    <label class="control-label"> Celular </label><span class="text-red">*</span>
                    <asp:TextBox ID="txtCelular" runat="server" CssClass="form-control" AutoComplete="off" MaxLength="10" onkeypress="ValorNum();" onpaste="return false;" oncopy="return false;"></asp:TextBox>                    
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Teléfono vacio." ControlToValidate="txtCelular" ></asp:RequiredFieldValidator>
                </div>
                 
            </div>
            <div class="row">
                <div class="col-md-3 col-lg-3">
                    <label class="control-label"> Correo </label>                    
                    <div class="input-group">
                        <div class="input-group-prepend">
                          <span class="input-group-text">
                            <i class="far fa-envelope fa-fw"></i>
                          </span>
                        </div>
                            <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" AutoComplete="off" placeholder="name@correo.com" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                    </div>
                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Correo vacio" ControlToValidate="txtCorreo" ></asp:RequiredFieldValidator>--%>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ToolTip="Formato correo invalido"
                            ControlToValidate="txtCorreo" Display="Dynamic" ErrorMessage="Correo invalido" 
                            SetFocusOnError="True" CssClass="text-red text-xs"
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" > </asp:RegularExpressionValidator>
                </div>  
                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> Departamento</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpDepartamento" runat="server" CssClass="form-control"  AutoPostBack="true" OnSelectedIndexChanged="drpDepartamento_SelectedIndexChanged" >                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="No. Documento vacio" ControlToValidate="drpDepartamento" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> Municipio</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpMunicipio" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpMunicipio_SelectedIndexChanged" AutoPostBack="true">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Municipio vacio" ControlToValidate="drpMunicipio" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> Dirección: </label><span class="text-red">*</span> 
                        <asp:TextBox ID="txtLuis" runat="server" CssClass="form-control text-bold text-blue" AutoComplete="off" onpaste="return false;" oncopy="return false;" onkeypress="Direccion();"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="text-red" Display="Dynamic" ToolTip="Campo requerido" ValidationGroup="Registro"
                            ErrorMessage="*" ControlToValidate="txtLuis"></asp:RequiredFieldValidator>                    
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-6 col-lg-6">
                    <div class="form-group">
                        <label class="control-label"> IPS</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpIps" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" Display="Dynamic" CssClass="text-red text-xs" InitialValue="-1" ValidationGroup="Registro"
                            ErrorMessage="Ips vacia" ControlToValidate="drpIps" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-6 col-lg-6"> 
                    <div class="form-group">
                        <label class="control-label">Archivo Proceso</label><span class="text-red">*</span>
                        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" />
                        <h5><small class="Sub-heading">Cargar archivo PDF (.pdf)</small></h5>
                    </div>
                </div>
            </div>
           <%-- <hr />--%>
            
             <%--<div class="row">
               <div class="col-md-12 col-lg-12"><b class="text-blue"> GENERAR DIRECCIÓN</b> </div>

              
                <div class="col-md-3 col-lg-3">
                    <b class="labelNew"> Abreviatura 1</b>
                    <asp:DropDownList ID="ddtUbicaciones" runat="server" onChange="Concatenar()" CssClass="form-control input-sm">
                    </asp:DropDownList>
                </div>
                <div class="col-md-2 col-lg-2">
                    <b class="labelNew"> No - Letra:</b>
                    <asp:TextBox ID="txtTexto" runat="server" onKeyUp="Concatenar()" onKeyPress="return alphanumeric();" MaxLength="4" AutoComplete="Off"
                        ToolTip="Números y Letras" CssClass="form-control input-sm" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                </div>
                
                <div class="col-md-2 col-lg-2">
                    <b class="labelNew">Cardinal</b>
                    <asp:DropDownList ID="ddtCardinal2" runat="server" onChange="Concatenar()" CssClass="form-control input-sm">
                    </asp:DropDownList>
                </div>
               
                <div class="col-md-2 col-lg-2">
                    <b class="labelNew">No - Letra:</b>
                    <asp:TextBox ID="txtNumero" runat="server" onKeyUp="Concatenar()" onKeyPress="return alphanumeric();" MaxLength="4" AutoComplete="Off"
                        ToolTip="Números y Letras" CssClass="form-control input-sm" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                </div>

                
                <div class="col-md-1 col-lg-1">
                    <b class="labelNew">84</b>
                    <asp:TextBox ID="txtNumero1" runat="server" onkeypress="ValorNum();" onKeyUp="Concatenar();" AutoComplete="Off"
                        CssClass="form-control input-sm" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                </div>
                <div class="col-md-2 col-lg-2">
                    <b class="labelNew">Cardinal</b>
                    <asp:DropDownList ID="ddtCardinal" runat="server" onChange="Concatenar()" CssClass="form-control input-sm">
                    </asp:DropDownList>
                </div>
           
                    <div class="col-md-3 col-lg-3">
                        <b class="labelNew">Abreviatura 2</b>
                        <asp:DropDownList ID="ddlUbicaciones1" runat="server" onChange="Concatenar()" CssClass="form-control input-sm">
                        </asp:DropDownList>
                    </div>
                                    
                    <div class="col-md-2 col-lg-2">
                        <b class="labelNew">No - Letra:</b>
                        <asp:TextBox ID="txtNumero2" runat="server" onKeyUp="Concatenar();" AutoComplete="Off" CssClass="form-control input-sm" MaxLength="20" onKeyPress="return alphanumeric();" 
                        ToolTip="Números y Letras" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                    </div>
                    <div class="col-md-3 col-lg-3">
                        <b class="labelNew">Abreviatura 3:</b>
                        <asp:DropDownList ID="ddlUbicaciones2" runat="server" onChange="Concatenar()" CssClass="form-control input-sm">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-2 col-lg-2">
                        <b class="labelNew">No - Letra:</b>
                        <asp:TextBox ID="txtNumero3" runat="server" onKeyUp="Concatenar();" AutoComplete="Off" CssClass="form-control input-sm" MaxLength="17" onKeyPress="return alphanumericEspacio();"
                        ToolTip="Números y Letras" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                    </div>
                 
                
            </div>--%>
                      
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="row">                
                         <div class="col-md-2 col-lg-2">
                            <div class="form-group">
                                <label class="control-label"> Tipo Reingreso</label>
                                <asp:DropDownList ID="drpTipoReingreso" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpTipoReingreso_SelectedIndexChanged">
                                    <asp:ListItem Text="Exclusión" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Inclusion" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Ninguno" Value="0" Selected="True"></asp:ListItem>
                                </asp:DropDownList>                       
                            </div>
                        </div>
                         <div class="col-md-2 col-lg-2" runat="server" id="rBeneficiarios" visible="false">
                            <div class="form-group">
                                <label class="control-label"> No.Beneficiarios </label><span class="text-red">*</span> 
                                <asp:TextBox ID="txtNoBeneficiarios" runat="server" CssClass="form-control" AutoComplete="off" MaxLength="1" 
                                    onpaste="return false;" oncopy="return false;" onkeypress="ValorNum();"></asp:TextBox>                                          
                            </div>
                        </div>
                         <div class="col-md-8 col-lg-8" runat="server" id="rTipoReingreso" visible="false"> 
                            <div class="form-group">
                                <label class="control-label">
                                    <asp:Label ID="lblTipoReingreso" runat="server" Text=""></asp:Label>
                                </label><span class="text-red">*</span>
                                <asp:FileUpload ID="FileUpload2" runat="server" CssClass="form-control" />
                                <h5><small class="Sub-heading">Cargar archivo PDF (.pdf)</small></h5>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
            
            
        </div>
        <div class="card-footer">
            <button type="button" class="btn btn-primary btn-block" data-toggle="modal" data-target="#myModal">REGISTRAR DATOS</button>
            <%--<asp:Button ID="btnRegistrar" runat="server" Text="Registrar" 
                ValidationGroup="Registro" CssClass="btn btn-success" OnClick="btnRegistrar_Click" />--%>
            
           <%-- <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Button" CausesValidation="false" />--%>            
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
                       
                    
                        <div class="form-group" id="tDocEmpleadorConf" runat="server">
                            <label class="control-label"> Tipo Doc. Empleador</label><span class="text-red">*</span>
                            <asp:DropDownList ID="drpTipoDocEmpleadorConf" runat="server" CssClass="form-control">                                    
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" Display="Dynamic" ValidationGroup="Registro" InitialValue="-1" CssClass="text-red text-xs"
                                ErrorMessage="Tipo Documento empleador vacio" ControlToValidate="drpTipoDocEmpleadorConf" ></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="CompareValidator3" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Tipo Doc.Emp diferentes" ControlToCompare="drpTpoDocEmpleador" ControlToValidate="drpTipoDocEmpleadorConf"></asp:CompareValidator>
                        </div>
                    

                    <div class="form-group" id="NDocEmpleadorConf" runat="server">
                        <label class="control-label"> No.Doc. Empleador </label><span class="text-red">*</span>
                        <asp:TextBox ID="txtDocumentoEmpConf" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" Display="Dynamic" ValidationGroup="Registro" CssClass="text-red text-xs"
                                ErrorMessage="No. Documento empleador vacio." ControlToValidate="txtDocumentoEmpConf" ></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator4" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Documentos Emp. diferentes" ControlToCompare="txtDocEmpleador" ControlToValidate="txtDocumentoEmpConf"></asp:CompareValidator>
                    </div>
             
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cerrar</button>
                    <asp:Button ID="btnRegistrar" runat="server" Text="CONFIRMAR DATOS" 
                        ValidationGroup="Registro" CssClass="btn btn-success" OnClick="btnRegistrar_Click" />
                   <%-- <asp:Button ID="Button1" runat="server" Text="CONFIRMAR DATOS" 
                            ValidationGroup="Registro" CssClass="btn btn-success" OnClick="btnRegistrar_Click" />   --%>                               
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
                    url: "../Pages/reingreso.aspx/BuscarOcupacion",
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

