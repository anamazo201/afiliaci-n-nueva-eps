<%@ Page Title="" Language="C#" MasterPageFile="~/master/ViewMasterPage.master" AutoEventWireup="true" CodeFile="VisorNeps.aspx.cs" Inherits="master_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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
    <style type="text/css">
        .padding {
            padding-right: 1px !important;
            padding-left: 1px !important;
        }

        .padding-right {
            padding-right: 1px !important;
            padding-left: 1px !important;
        }

        .labelNew {
            font-size: 12px !important;
            margin-top: 5px !important;
        }

        .input-sm {
            font-size: 12px !important;
        }

        .cardbody {
            padding-top: 2px !important;
            padding-bottom: 10px !important;
        }

        .cardnew {
            margin-bottom: 8px !important;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row">
        <div class="col-lg-7 padding-right">
            <div class="card ">
                <div class="">
                    <div class="pull-right box-tools">
                        <%-- <asp:Button ID="btnAtrasPdf" runat="server" Text="<" CausesValidation="false" CssClass="btn btn-primary btn-sm"
                            ToolTip="Atras" />
                        <asp:Label ID="lblPag" runat="server" Text="1/7" CssClass="text-green text-bold text-sm"></asp:Label>
                        <asp:Button ID="btnSiguientePdf" runat="server" Text=">" CausesValidation="false"
                            CssClass="btn btn-primary btn-sm" ToolTip="Siguiente" />--%>
                        <div class="row">
                            <div class="col-md-2 col-lg-2">
                                     <b>No.Formulario:</b><br />
                                    <asp:Label ID="lblNoFormulario" runat="server" Text="" CssClass="text-blue text-bold text-sm"></asp:Label>
                            </div>
                            <div class="col-md-2 col-lg-2 labelNew">
                                 <b>Fecha Solicitud:</b><br />
                                  <asp:Label ID="lblFechaSolicitud" runat="server" Text="" CssClass="text-blue text-bold"></asp:Label>
                             </div>
                            <div class="col-md-2 col-lg-2 labelNew">
                                <b>Tipo Regimen:</b><br />
                                  <asp:Label ID="lblTipoRegimen" runat="server" Text="" CssClass="text-blue text-bold"></asp:Label>
                            </div>
                            <div class="col-md-4 col-lg-4 labelNew">
                                <b>Tipo Cotizante:</b><br />
                                  <asp:Label ID="lblTipoCotizante" runat="server" Text="" CssClass="text-blue text-bold"></asp:Label>
                            </div>
                            <div class="col-md-2 col-lg-2 labelNew">
                             <a href="Ask.aspx" class="btn btn-dark btn-icon-split btn-sm" title="Ir al Inicio">
                                <span class="icon text-blue">
                                    <i class="fas fa-arrow-left"></i>
                                </span>
                                <span class="text text-bold" title="Ir al Inicio">Inicio</span>
                              </a>
                            </div>
                       </div>
                    </div>
                </div>

                <div class="">
                    <asp:Literal ID="ltTable" runat="server" />
                </div>
            </div>
        </div>
        <div class="col-lg-5 padding">
               <div class="row">
                   <div class="col-md-3 col-lg-3 text-sm">
                       <div class="description-block border-right">
                            <b>TIPO REGISTRO: </b><asp:Label ID="lblTipoCaptura" runat="server" Text="" CssClass="text text-warning text-bold text-sm"></asp:Label>
                        </div>
                    </div> 
                   <div class="col-md-3 col-lg-3 text-sm" id="rwDif" runat="server" visible="false">
                       <div class="description-block border-right">
                         <b>DIFERENCIAS: </b><br /> <asp:LinkButton ID="lnkDiferencias" runat="server" CssClass="small-box-footer text-red text-bold" data-toggle="modal" data-target="#myModalDif"> </asp:LinkButton>
                        </div>
                    </div>
                   <%--<div class="col-md-2 col-lg-2 text-sm">
                      
                    </div> --%>

                   <div class="col-md-6 col-lg-6 text-sm">
                       <div class="description-block border-right">
                            <asp:Label ID="Label1" runat="server" Text="" CssClass="text text-red text-bold text-sm"></asp:Label>
                        </div>
                    </div>                   
                </div>
             <asp:Panel ID="pnlEncabezado" runat="server">
                    <div class="card cardnew">
                        <div class="card-header">
                            <h3 class="card-title text-sm">
                                <i class="fas fa-edit"></i> Datos de Tramite</h3>
                        </div>
                        <div class="card-body cardbody">
                            <div class="row">
                                <div class="col-md-3 col-lg-3">
                                    <label class="control-label labelNew">Fecha Solicitud </label>
                                    <div class="input-group input-group-sm">
                                        <div class="input-group-prepend">
                                            <span class="input-group-text">
                                                <i class="far fa-calendar-alt"></i>
                                            </span>
                                        </div>
                                        <asp:TextBox ID="txtFSolicitud" runat="server" CssClass="form-control text-sm" MaxLength="10" AutoComplete="Off" onkeyup="mascara(this,'/',patron,true)" OnTextChanged="txtFSolicitud_TextChanged"></asp:TextBox>
                                        
                                    </div>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Tramite"
                                            ErrorMessage="*" ControlToValidate="txtFSolicitud" ToolTip="Fecha vacia"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="DateValidator" ControlToValidate="txtFSolicitud" ToolTip="Fecha Incorrecta"
                                            Display="Dynamic" EnableClientScript="true" runat="server" ErrorMessage="Fecha Incorrecta"
                                            ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                                            SetFocusOnError="true" CssClass="text-red text-xs"> </asp:RegularExpressionValidator>
                                </div>                               
                                <%--<div class="col-md-4 col-lg-4">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Tipo afiliado</label>
                                        <asp:DropDownList ID="drpTipoAfiliado" runat="server" CssClass="form-control">
                                            <asp:ListItem Text="Cotizante" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Cabeza de familia" Value="2"></asp:ListItem>                                           
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Tramite"
                                            ErrorMessage="*" ToolTip="Seleccione el tipo afiliado" ControlToValidate="drpTipoAfiliado"></asp:RequiredFieldValidator>
                                    </div>
                                </div>--%>                                
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Tipo regimen</label>
                                        <asp:DropDownList ID="drpRegimen" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpRegimen_SelectedIndexChanged">
                                            <asp:ListItem Text="Subsidiado" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Contributivo" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Tramite"
                                            ErrorMessage="*" ToolTip="Seleccione el tipo regimen" ControlToValidate="drpRegimen"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-6 col-lg-6">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Tipo cotizante</label>
                                        <asp:DropDownList ID="drpTipoCotizante" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpTipoCotizante_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Tramite"
                                            ErrorMessage="*" ToolTip="Tipo cotizante vacio" ControlToValidate="drpTipoCotizante"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="card-footer">
                            <asp:Label ID="lblmensajeInicio" runat="server" Text="" CssClass="text-sm text-danger text-bold text-uppercase"></asp:Label>
                            <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" ValidationGroup="Tramite" CssClass="btn btn-dark btn-sm" OnClick="btnAceptar_Click"  />
                        </div>
                    </div>
                </asp:Panel>
            <%--<asp:UpdatePanel ID="UpdatePanel2" runat="server">
                <ContentTemplate>--%>
                    <asp:Panel ID="pn1" runat="server" Visible="false">
                    <%--Datos basicos--%>
                    <div class="card cardnew">
                        <div class="card-header">
                            <h3 class="card-title text-sm">
                                <i class="fas fa-edit"></i>
                                Datos Básicos del cotizante o Cabeza de familia</h3>
                        </div>

                        <div class="card-body cardbody">
                            <div class="row">
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">T.Documento</label>
                                        <asp:DropDownList ID="drpTipoDocumentoCot" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpTipoDocumentoCot_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Tipo Documento vacio" ControlToValidate="drpTipoDocumentoCot"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">No.Documento </label>
                                        <div class="input-group input-group-sm">
                                            <asp:TextBox ID="txtNoDocumentoCot" runat="server" CssClass="form-control text-uppercase" onkeypress="ValorNum();" AutoComplete="off" onpaste="return false;" oncopy="return false;" OnTextChanged="txtNoDocumentoCot_TextChanged"></asp:TextBox>
                                            <span class="input-group-btn">
                                                <asp:Button ID="btnCot" runat="server" Text="..." CssClass="btn btn-info btn-flat btn-sm" />
                                            </span>
                                        </div>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumentoCot"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">P. Apellido </label>
                                        <asp:TextBox ID="txtPApellido" runat="server" CssClass="form-control text-uppercase" onkeypress="SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;" OnTextChanged="txtPApellido_TextChanged1"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="P.Apellido vacio" ControlToValidate="txtPApellido"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">S. Apellido </label>
                                        <asp:TextBox ID="txtSApellido" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;" OnTextChanged="txtSApellido_TextChanged"></asp:TextBox>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="S.Apellido vacio" ControlToValidate="txtSApellido"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div>
                                
                            </div>
                            <div class="row">
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">P. Nombre </label>
                                        <asp:TextBox ID="txtPNombre" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;" OnTextChanged="txtPNombre_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="P.Nombre vacio" ControlToValidate="txtPNombre"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">S. Nombre </label>
                                        <asp:TextBox ID="txtSNombre" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;" OnTextChanged="txtSNombre_TextChanged"></asp:TextBox>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="S.Nombre vacio" ControlToValidate="txtSNombre"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Sexo Biológico</label>
                                        <asp:DropDownList ID="drpSexo" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpSexo_SelectedIndexChanged" >
                                            <asp:ListItem Text="1.M" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="2.F" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Sexo biológico vacio" ControlToValidate="drpSexo"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                               
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Sexo Identificación</label>
                                        <asp:DropDownList ID="drpSexoIdenti" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpSexoIdenti_SelectedIndexChanged" >
                                            <asp:ListItem Text="1.Femenino" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="2.Masculino" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="3.Transgenero" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="4.No Binario" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="5.Otro" Value="5"></asp:ListItem>
                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Sexo identificación vacio" ControlToValidate="drpSexoIdenti"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                
                            </div>
                            <div class="row">
                                <div class="col-md-3 col-lg-3" id ="rwtextSexo" runat="server" visible="false">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Sexo otro</label>                                        
                                        <asp:TextBox ID="txtSexoIndent" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;" OnTextChanged="txtSexoIndent_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator31" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Sexo otro" ControlToValidate="txtSexoIndent"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-4 col-lg-4">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Nacionalidad</label>
                                        <asp:DropDownList ID="drpNacionalidadCot" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpNacionalidadCot_SelectedIndexChanged">                                            
                                        </asp:DropDownList>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator40" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Nacionalidad vacia" ControlToValidate="drpNacionalidadCot"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div>
                                <div class="col-md-5 col-lg-5">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Departamento (Lugar)</label>
                                        <asp:DropDownList ID="drpDepartamentoLugar" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpDepartamentoLugar_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator42" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                                            ErrorMessage="Departamento vacio" ControlToValidate="drpDepartamentoLugar"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div>
                                                             
                            </div>
                            <div class="row">
                                <div class="col-md-5 col-lg-5">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Municipio (Lugar)</label>
                                        <asp:DropDownList ID="drpMunicipioLugar" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpMunicipioLugar_SelectedIndexChanged" >
                                        </asp:DropDownList>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator43" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                                            ErrorMessage="Municipio vacio" ControlToValidate="drpMunicipioLugar"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div>   
                                <div class="col-md-3 col-lg-3">
                                    <label class="control-label labelNew">Fecha Nacimiento </label>
                                    <div class="input-group input-group-sm">
                                        <div class="input-group-prepend">
                                            <span class="input-group-text">
                                                <i class="far fa-calendar-alt"></i>
                                            </span>
                                        </div>
                                        <asp:TextBox ID="txtFNacimiento" runat="server" CssClass="form-control text-sm" MaxLength="10" AutoComplete="Off" onkeyup="mascara(this,'/',patron,true)" OnTextChanged="txtFNacimiento_TextChanged"></asp:TextBox>                                        
                                    </div>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Fecha vacia" ControlToValidate="txtFNacimiento"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="txtFNacimiento" ToolTip="Fecha Incorrecta"
                                            Display="Dynamic" EnableClientScript="true" runat="server" ErrorMessage="Fecha Incorrecta"
                                            ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                                            SetFocusOnError="true" CssClass="text-red text-xs"> </asp:RegularExpressionValidator>
                                </div>
                                <div class="col-md-4 col-lg-4">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Etnia</label>
                                        <asp:DropDownList ID="drpEtniaCot" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpEtniaCot_SelectedIndexChanged">
                                            <asp:ListItem Text="1.Indígena" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="2.Rrom (gitano)" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="3.Raizal (San Andrés y Providencia y Santa Catalina)" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="4.Palenquero (San Basilio de Palenque)" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="5.Población Negra, Afrodescendientes" Value="5"></asp:ListItem>
                                            <asp:ListItem Text="6.Ninguna" Value="6"></asp:ListItem>
                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator44" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                                            ErrorMessage="Etnia vacia" ControlToValidate="drpEtniaCot"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                
                           </div>
                            <div class="row">
                                <div class="col-md-3 col-lg-3" id="rwEtnia" runat="server" visible="false">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Comu. Indigena</label>                                        
                                        <asp:TextBox ID="txtComunidadIndigena" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;" OnTextChanged="txtComunidadIndigena_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Comunidad Indig." ControlToValidate="txtComunidadIndigena"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Discapacidad</label>
                                        <asp:DropDownList ID="drpDiscapacidadCot" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpDiscapacidadCot_SelectedIndexChanged">
                                            <asp:ListItem Text="1.Si" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="2.No" Value="2"></asp:ListItem>                                           
                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                                            ErrorMessage="Discapacidad vacia" ControlToValidate="drpDiscapacidadCot"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-6 col-lg-6" id="rwCategoria" runat="server" visible="false">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Categoría</label>
                                        <asp:DropDownList ID="drpCategoriaCot" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpCategoriaCot_SelectedIndexChanged">
                                            <asp:ListItem Text="1.Discapacidad física" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="2.Discapacidad auditiva" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="3.Discapacidad visual" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="4.Sordoceguera" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="5.Discapacidad intelectual" Value="5"></asp:ListItem>
                                            <asp:ListItem Text="6.Discapacidad psicosocial (mental)" Value="6"></asp:ListItem>
                                            <asp:ListItem Text="7.Discapacidad múltiple" Value="7"></asp:ListItem>
                                            <asp:ListItem Text="9.Ninguna" Value="9"></asp:ListItem>                                        
                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator45" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                                            ErrorMessage="Categoría vacia" ControlToValidate="drpCategoriaCot"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <%--Datos Complenetarios--%>
                    <div class="card cardnew">
                        <div class="card-header">
                            <h3 class="card-title text-sm">
                                <i class="fas fa-edit"></i>Datos complementarios</h3>
                        </div>

                        <div class="card-body cardbody">
                            <div class="row">
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Clasf. SISBEN</label>
                                        <asp:DropDownList ID="drpEncuestaSISBEN" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpEncuestaSISBEN_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Sisben vacio" ControlToValidate="drpEncuestaSISBEN"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div>
                                <div class="col-md-9 col-lg-9">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Poblacion Especial</label>
                                        <asp:DropDownList ID="drpPoblacionEsp" runat="server" CssClass="form-control" AutoPostBack ="true" OnSelectedIndexChanged="drpPoblacionEsp_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Población vacia" ControlToValidate="drpPoblacionEsp"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div>                                
                            </div>

                            <div class="row">
                                <div class="col-md-12 col-lg-12">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Dirección</label>
                                        <asp:TextBox ID="txtLuis" runat="server" CssClass="form-control text-bold text-blue text-uppercase" AutoComplete="off" onpaste="return false;" oncopy="return false;" onkeypress="Direccion();" OnTextChanged="txtLuis_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" CssClass="text-red text-xs" Display="Dynamic" ToolTip="Campo requerido" ValidationGroup="Registro"
                                            ErrorMessage="Dirección vacia" ControlToValidate="txtLuis"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-5 col-lg-5">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Departamento</label>
                                        <asp:DropDownList ID="drpDepartamento" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpDepartamento_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                                            ErrorMessage="Departamento vacio" ControlToValidate="drpDepartamento"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-5 col-lg-5">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Municipio</label>
                                        <asp:DropDownList ID="drpMunicipio" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpMunicipio_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator20" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                                            ErrorMessage="Municipio vacio" ControlToValidate="drpMunicipio"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-2 col-lg-2">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Zona</label>
                                        <asp:DropDownList ID="drpZona" runat="server" CssClass="form-control">
                                            <asp:ListItem Text="1.Cabecera Municipal" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="2.Centro Poblado" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="3.Rural Disperso" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="4.Resto Rural" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Zona vacia" ControlToValidate="drpZona"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Tel. movil </label>
                                        <asp:TextBox ID="txtCelular" runat="server" CssClass="form-control" AutoComplete="off" MaxLength="10" onkeypress="ValorNum();" onpaste="return false;" oncopy="return false;" OnTextChanged="txtCelular_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Teléfono vacio." ControlToValidate="txtCelular"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Teléfono fijo </label>
                                        <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" AutoComplete="off" MaxLength="10" onkeypress="ValorNum();" onpaste="return false;" oncopy="return false;" OnTextChanged="txtTelefono_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6 col-lg-6">
                                    <label class="control-label labelNew">Correo </label>
                                    <div class="input-group input-group-sm">
                                        <div class="input-group-prepend">
                                            <span class="input-group-text">
                                                <i class="far fa-envelope fa-fw"></i>
                                            </span>
                                        </div>
                                        <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" AutoComplete="off" placeholder="name@correo.com" onpaste="return false;" oncopy="return false;" OnTextChanged="txtCorreo_TextChanged"></asp:TextBox>
                                    </div>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ToolTip="Formato correo invalido"
                                        ControlToValidate="txtCorreo" Display="Dynamic" ErrorMessage="Correo invalido"
                                        SetFocusOnError="True" CssClass="text-red text-xs"
                                        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"> </asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12 col-lg-12">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">IPS</label>
                                        <asp:DropDownList ID="drpIps" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpIps_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                                            ErrorMessage="Ips vacio" ControlToValidate="drpIps"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-md-12 col-lg-12">
                                    <asp:Label ID="lblDatosComplementarios" runat="server" Text="" CssClass="text-red text-sm text-bold text-uppercase"></asp:Label>
                                    <asp:Button ID="btnTramite" runat="server" Text="DATOS TRAMITE"
                                        CssClass="btn btn-primary btn-sm btn-block" OnClick="btnTramite_Click"  />
                                    <asp:Button ID="btnDatosEmpBenef" runat="server" Text="DATOS EMPRESA - BENEFICIARIOS"
                                        ValidationGroup="Registro" CssClass="btn btn-dark btn-sm btn-block" OnClick="btnDatosEmpBenef_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    </asp:Panel>

                    <asp:Panel ID="pnl2" runat="server" Visible="false">
                     <%--Datos Empresa--%>
                    <div class="card cardnew" id="rwTitleEmpresa" runat="server">
                        <div class="card-header">
                            <h6 class="card-title text-sm"></h6>
                            <div class="card-tools">
                                <asp:LinkButton ID="lnk" runat="server" CssClass="btn btn-tool text-bold" Text="Ocultar Datos Empresa" OnClick="lnk_Click"></asp:LinkButton>
                                <%--<button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                                    <i class="fas fa-minus"></i>
                                </button>--%>
                            </div>
                        </div>
                    </div>
                    <div class="card cardnew" id="rwEmpresa" runat="server">
                        <div class="card-header">
                            <h3 class="card-title text-sm"> <i class="fas fa-edit"></i>Datos Empresa</h3>                            
                        </div>

                        <div class="card-body cardbody">
                            <div class="row">                                
                                <div class="col-md-2 col-lg-2">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">T.Documento</label>
                                        <asp:DropDownList ID="drpTpoDocEmpleador" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpTpoDocEmpleador_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator29" runat="server" Display="Dynamic" CssClass="text-red text-xs" InitialValue="-1" ValidationGroup="Registro"
                                            ErrorMessage="Tipo Doc.empleador vacio" ControlToValidate="drpTpoDocEmpleador"></asp:RequiredFieldValidator>
                                    </div>
                                </div>

                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">No.Documento</label>
                                        <div class="input-group input-group-sm"> 
                                            <asp:TextBox ID="txtDocEmpleador" runat="server" CssClass="form-control text-uppercase" AutoComplete="off" onpaste="return false;" oncopy="return false;" OnTextChanged="txtDocEmpleador_TextChanged"></asp:TextBox>
                                            <span class="input-group-btn">
                                                <asp:Button ID="btnConsultaEmpresa" runat="server" Text="..." CssClass="btn btn-info btn-flat btn-sm" OnClick="btnConsultaEmpresa_Click" />
                                            </span>
                                        </div>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="No. Documento vacio." ControlToValidate="txtDocEmpleador"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-7 col-lg-7">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Razón social </label>
                                        <asp:TextBox ID="txtRazonSocial" runat="server" CssClass="form-control text-uppercase" placeholder="Nombre/Razón social" AutoComplete="off" onpaste="return false;" oncopy="return false;" OnTextChanged="txtRazonSocial_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator28" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Razón social vacia." ControlToValidate="txtRazonSocial"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12 col-lg-12">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Dirección</label>
                                        <asp:TextBox ID="txtDireEmpleador" runat="server" CssClass="form-control text-bold text-blue text-uppercase"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator22" runat="server" CssClass="text-red text-sm" Display="Dynamic" ToolTip="Campo requerido" ValidationGroup="Registro"
                                            ErrorMessage="Dirección vacia" ControlToValidate="txtDireEmpleador"></asp:RequiredFieldValidator>
                                    </div>
                                </div>

                            </div>
                            <div class="row">
                                <div class="col-md-4 col-lg-4">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Departamento</label>
                                        <asp:DropDownList ID="drpDepartamentoEmp" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpDepartamentoEmp_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator23" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                                            ErrorMessage="Departamento vacio" ControlToValidate="drpDepartamentoEmp"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-4 col-lg-4">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Municipio</label>
                                        <asp:DropDownList ID="drpMunicipioEmp" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator24" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                                            ErrorMessage="Municipio vacio" ControlToValidate="drpMunicipioEmp"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-4 col-lg-4">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Tel. movil </label>
                                        <asp:TextBox ID="txtCelularEmp" runat="server" CssClass="form-control" AutoComplete="off" MaxLength="10" onkeypress="ValorNum();" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator26" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Teléfono movil vacio." ControlToValidate="txtCelularEmp"></asp:RequiredFieldValidator>
                                    </div>
                                </div>

                            </div>
                            <div class="row">
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Teléfono fijo </label>
                                        <asp:TextBox ID="txtTelefonoEmp" runat="server" CssClass="form-control" AutoComplete="off" MaxLength="10" onkeypress="ValorNum();" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6 col-lg-6">
                                    <label class="control-label labelNew">Correo </label>
                                    <div class="input-group input-group-sm">
                                        <div class="input-group-prepend">
                                            <span class="input-group-text">
                                                <i class="far fa-envelope fa-fw"></i>
                                            </span>
                                        </div>
                                        <asp:TextBox ID="txtCorreoEmp" runat="server" CssClass="form-control" AutoComplete="off" placeholder="name@correo.com" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                                    </div>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ToolTip="Formato correo invalido"
                                        ControlToValidate="txtCorreoEmp" Display="Dynamic" ErrorMessage="Correo invalido"
                                        SetFocusOnError="True" CssClass="text-red text-xs"
                                        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"> </asp:RegularExpressionValidator>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <label class="control-label labelNew">Fecha Ingreso </label>
                                    <div class="input-group input-group-sm">
                                        <div class="input-group-prepend">
                                            <span class="input-group-text">
                                                <i class="far fa-calendar-alt"></i>
                                            </span>
                                        </div>
                                        <asp:TextBox ID="txtFIngreso" runat="server" CssClass="form-control text-sm" MaxLength="10" AutoComplete="Off" onkeyup="mascara(this,'/',patron,true)" OnTextChanged="txtFIngreso_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator21" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                            ErrorMessage="Fecha vacia" ControlToValidate="txtFIngreso"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator4" ControlToValidate="txtFIngreso" ToolTip="Fecha Incorrecta"
                                            Display="Dynamic" EnableClientScript="true" runat="server" ErrorMessage="Fecha Incorrecta"
                                            ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                                            SetFocusOnError="true" CssClass="text-red text-xs"> </asp:RegularExpressionValidator>
                                    </div>
                                </div>

                            </div>
                   
                            <div class="row">
                                <div class="col-md-9 col-lg-9">
                                    <div style="display: none;">
                                        <asp:TextBox ID="IdOcupacion" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="form-group">                                        
                                        <label class="control-label labelNew">Ocupación o Cargo</label>
                                        <div class="input-group input-group-sm">
                                            <div class="input-group-prepend">
                                                    <span class="input-group-text">
                                                        <i class="fa fa-search fa-fw"></i>
                                                    </span>
                                                </div>
                                            <asp:TextBox ID="txtOcupacion" runat="server" CssClass="form-control" placeholder="Ocupación" Autocomplete="off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator25" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                                ErrorMessage="Ocupación vacia" ControlToValidate="txtOcupacion"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="form-group">                                        
                                        <label class="control-label labelNew">Salario</label>
                                        <div class="input-group input-group-sm">
                                            <div class="input-group-prepend">
                                                    <span class="input-group-text"> $</span>
                                                </div>
                                            <asp:TextBox ID="txtSalario" runat="server" CssClass="form-control" AutoComplete="off" onkeyup="format1(this)" onkeypress="ValorNum();" onchange="format1(this)" onpaste="return false;" oncopy="return false;" OnTextChanged="txtSalario_TextChanged"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator27" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                                ErrorMessage="Cantidad vacio" ControlToValidate="txtSalario"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <%--<div class="row">
                                <div class="col-md-12 col-lg-12">
                                    <asp:Button ID="Button1" runat="server" Text="DATOS BÁSICOS" ValidationGroup="Benef" CssClass="btn btn-dark btn-sm btn-block" />
                                    <asp:Button ID="Button2" runat="server" Text="REGISTRAR AFILIACIÓN" ValidationGroup="Benef" CssClass="btn btn-success btn-sm btn-block" />
                                </div>
                            </div>--%>
                        </div>
                    </div>

                    <%--Datos beneficiario--%>
                    <div class="card cardnew">
                        <div class="card-header">
                            <h3 class="card-title text-sm"><i class="fas fa-edit"></i>Datos Beneficiario</h3>
                            <div class="card-tools">
                                <div class="input-group input-group-sm" style="width: 90px;">
                                    <asp:TextBox ID="txtCantBeneficiarios" runat="server" CssClass="form-control form-control-sm text-xs" placeholder="Cantidad Benef." AutoComplete="off" onkeypress="ValorNum();"></asp:TextBox>
                                  </div>                              
                            </div>
                        </div>

                        <div class="card-body cardbody">
                            <div class="row">
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">P. Apellido </label>
                                        <asp:TextBox ID="txtPApellidoB" runat="server" CssClass="form-control text-uppercase" AutoComplete="off" onkeypress="SoloTexto();" onpaste="return false;" oncopy="return false;" OnTextChanged="txtPApellidoB_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator30" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef"
                                            ErrorMessage="Primer apellido vacio" ControlToValidate="txtPApellidoB"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">S. Apellido </label>
                                        <asp:TextBox ID="txtSApellidoB" runat="server" CssClass="form-control text-uppercase" AutoComplete="off" onkeypress="SoloTexto();" onpaste="return false;" oncopy="return false;" OnTextChanged="txtSApellidoB_TextChanged"></asp:TextBox>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator31" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef"
                                            ErrorMessage="No. Documento vacio" ControlToValidate="txtSApellidoB"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">P. Nombre </label>
                                        <asp:TextBox ID="txtPNombreB" runat="server" CssClass="form-control text-uppercase" AutoComplete="off" onkeypress="SoloTexto();" onpaste="return false;" oncopy="return false;" OnTextChanged="txtPNombreB_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator32" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef"
                                            ErrorMessage="Primer nombre vacio" ControlToValidate="txtPNombreB"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">S. Nombre </label>
                                        <asp:TextBox ID="txtSNombreB" runat="server" CssClass="form-control text-uppercase" AutoComplete="off" onkeypress="SoloTexto();" onpaste="return false;" oncopy="return false;" OnTextChanged="txtSNombreB_TextChanged"></asp:TextBox>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator40" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef"
                                            ErrorMessage="No. Documento vacio" ControlToValidate="txtSNombreB"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div>

                            </div>
                            <div class="row">
                                 <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Tipo.Ident</label>
                                        <asp:DropDownList ID="drpTipoDocumentoB" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpTipoDocumentoB_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator33" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Benef"
                                            ErrorMessage="Tipo Documento vacio" ControlToValidate="drpTipoDocumentoB"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">No.Documento </label>
                                        <asp:TextBox ID="txtNoDocumentoB" runat="server" CssClass="form-control" onkeypress="ValorNum();" AutoComplete="off" onpaste="return false;" oncopy="return false;" OnTextChanged="txtNoDocumentoB_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator34" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef"
                                            ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumentoB"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Sexo Biológico</label>
                                        <asp:DropDownList ID="drpSexoB" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpSexoB_SelectedIndexChanged">
                                            <asp:ListItem Text="1.M" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="2.F" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator35" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Benef"
                                            ErrorMessage="Sexo vacio" ControlToValidate="drpSexoB"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Sexo Identificación</label>
                                        <asp:DropDownList ID="drpSexoIdentiB" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpSexoIdentiB_SelectedIndexChanged">
                                            <asp:ListItem Text="1.Femenino" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="2.Masculino" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="3.Transgenero" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="4.No Binario" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="5.Otro" Value="5"></asp:ListItem>
                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Benef"
                                            ErrorMessage="Sexo identificación vacio" ControlToValidate="drpSexoIdentiB"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                
                            </div>
                            <div class="row">
                                <div class="col-md-3 col-lg-3" id ="rwtextSexoB" runat="server" visible="false">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Sexo otro</label>                                        
                                        <asp:TextBox ID="txtSexoIndentB" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;" OnTextChanged="txtSexoIndentB_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator46" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef"
                                            ErrorMessage="Sexo otro" ControlToValidate="txtSexoIndentB"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                
                                <div class="col-md-5 col-lg-5">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Nacionalidad</label>
                                        <asp:DropDownList ID="drpNacionalidadB" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpNacionalidadB_SelectedIndexChanged">                                            
                                        </asp:DropDownList>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator47" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Benef"
                                            ErrorMessage="Nacionalidad vacia" ControlToValidate="drpNacionalidadB"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div>
                                <div class="col-md-4 col-lg-4">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Departamento (Lugar)</label>
                                        <asp:DropDownList ID="drpDepartamentoLugarB" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpDepartamentoLugarB_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator48" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef" InitialValue="-1"
                                            ErrorMessage="Departamento vacio" ControlToValidate="drpDepartamentoLugarB"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div>
                            </div>
                            <div class="row">                                
                                <div class="col-md-4 col-lg-4">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Municipio (Lugar)</label>
                                        <asp:DropDownList ID="drpMunicipioLugarB" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpMunicipioLugarB_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator49" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef" InitialValue="-1"
                                            ErrorMessage="Municipio vacio" ControlToValidate="drpMunicipioLugarB"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div> 
                                <div class="col-md-4 col-lg-4">
                                    <label class="control-label labelNew">Fecha Nacimiento </label>
                                    <div class="input-group input-group-sm">
                                        <div class="input-group-prepend">
                                            <span class="input-group-text">
                                                <i class="far fa-calendar-alt"></i>
                                            </span>
                                        </div>
                                        <asp:TextBox ID="txtFNacimientoB" runat="server" CssClass="form-control text-sm" MaxLength="10" AutoComplete="Off" onkeyup="mascara(this,'/',patron,true)" OnTextChanged="txtFNacimientoB_TextChanged"></asp:TextBox>

                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator36" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef"
                                            ErrorMessage="Fecha vacia" ControlToValidate="txtFNacimientoB"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator7" ControlToValidate="txtFNacimientoB" ToolTip="Fecha Incorrecta"
                                            Display="Dynamic" EnableClientScript="true" runat="server" ErrorMessage="Fecha Incorrecta"
                                            ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                                            SetFocusOnError="true" CssClass="text-red text-xs"> </asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="col-md-4 col-lg-4">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew"> Parentesco</label>
                                        <asp:DropDownList ID="drpParentesco" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpParentesco_SelectedIndexChanged">                                    
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator38" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef"
                                            ErrorMessage="Parentesco vacio" InitialValue="-1" ControlToValidate="drpParentesco" ></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-4 col-lg-4">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Etnia</label>
                                        <asp:DropDownList ID="drpEtniaB" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpEtniaB_SelectedIndexChanged">
                                            <asp:ListItem Text="1.Indígena" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="2.Rrom (gitano)" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="3.Raizal (San Andrés y Providencia y Santa Catalina)" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="4.Palenquero (San Basilio de Palenque)" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="5.Población Negra, Afrodescendientes" Value="5"></asp:ListItem>
                                            <asp:ListItem Text="6.Ninguna" Value="6"></asp:ListItem>
                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator50" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef" InitialValue="-1"
                                            ErrorMessage="Etnia vacia" ControlToValidate="drpEtniaB"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3" id="rwEtniaB" runat="server" visible="false">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Comu. Indigena</label>                                        
                                        <asp:TextBox ID="txtComunidadIndigenaB" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;" OnTextChanged="txtComunidadIndigenaB_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator51" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef"
                                            ErrorMessage="Comunidad Indig." ControlToValidate="txtComunidadIndigenaB"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-2 col-lg-2">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Disca.</label>
                                        <asp:DropDownList ID="drpDiscapacidadB" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpDiscapacidadB_SelectedIndexChanged">
                                            <asp:ListItem Text="1.Si" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="2.No" Value="2"></asp:ListItem>                                           
                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator52" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef" InitialValue="-1"
                                            ErrorMessage="Discapacidad vacia" ControlToValidate="drpDiscapacidadB"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-3 col-lg-3" id="rwCategoriaB" runat="server" visible="false">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Categoría</label>
                                        <asp:DropDownList ID="drpCategoriaB" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpCategoriaB_SelectedIndexChanged">
                                            <asp:ListItem Text="1.Discapacidad física" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="2.Discapacidad auditiva" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="3.Discapacidad visual" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="4.Sordoceguera" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="5.Discapacidad intelectual" Value="5"></asp:ListItem>
                                            <asp:ListItem Text="6.Discapacidad psicosocial (mental)" Value="6"></asp:ListItem>
                                            <asp:ListItem Text="7.Discapacidad múltiple" Value="7"></asp:ListItem>
                                            <asp:ListItem Text="9.Ninguna" Value="9"></asp:ListItem>                                        
                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator53" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef" InitialValue="-1"
                                            ErrorMessage="Categoría vacia" ControlToValidate="drpCategoriaB"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <hr />
                            <div class="row">
                                <div class="col-md-4 col-lg-4">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew"> Departamento</label>
                                        <asp:DropDownList ID="drpDepartamentoB" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpDepartamentoB_SelectedIndexChanged" >                                    
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator39" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef" InitialValue="-1"
                                            ErrorMessage="Departamento vacio" ControlToValidate="drpDepartamentoB" ></asp:RequiredFieldValidator>
                                    </div>
                                </div> 
                                <div class="col-md-4 col-lg-4">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew"> Municipio</label>
                                        <asp:DropDownList ID="drpMunicipioB" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpMunicipioB_SelectedIndexChanged">                                    
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator41" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef" InitialValue="-1"
                                            ErrorMessage="Municipio vacio" ControlToValidate="drpMunicipioB" ></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12 col-lg-12">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">IPS</label>
                                        <asp:DropDownList ID="drpIpsB" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpIpsB_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator37" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef" InitialValue="-1"
                                            ErrorMessage="Ips vacio" ControlToValidate="drpIpsB"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-3 col-lg-3">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Clasf. SISBEN</label>
                                        <asp:DropDownList ID="drpEncuestaSISBENBen" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpEncuestaSISBENBen_SelectedIndexChanged">
                                        </asp:DropDownList>                                        
                                    </div>
                                </div>
                                <div class="col-md-9 col-lg-9">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Poblacion Especial</label>
                                        <asp:DropDownList ID="drpPoblacionEspBen" runat="server" CssClass="form-control" AutoPostBack ="true" OnSelectedIndexChanged="drpPoblacionEspBen_SelectedIndexChanged">
                                        </asp:DropDownList>                                        
                                    </div>
                                </div>                                
                            </div>
                            <%--<div class="row">&nbsp;</div>--%>
                            <hr />
                            <div class="row">
                                <div class="col-md-12 col-lg-12">
                                    <asp:Button ID="btnAgregar" runat="server" Text="Agregar" 
                                        ValidationGroup="Benef" CssClass="btn btn-info btn-sm" OnClick="btnAgregar_Click" />
                                </div>
                            </div>
                           
                            <div class="row">
                                <div class="col-md-12 col-lg-12">
                                    <asp:GridView ID="grBeneficiarios" runat="server" GridLines="None" Font-Size="11px"
                                    Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="15" AllowPaging="True" 
                                        AutoGenerateColumns="False" OnRowCommand="grBeneficiarios_RowCommand" OnRowDataBound="grBeneficiarios_RowDataBound" >
                                    <Columns>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Button ID="btnEditar" runat="server" Text="Editar" CssClass="btn btn-success btn-block btn-xs"
                                                    CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="Editar"/>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger btn-block btn-xs"
                                                    CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" OnClientClick="return confirm('Desea Eliminar el registro?')" CommandName="Eliminar"/>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="BeneficiarioId" HeaderText="Beneficiario" />
                                        <asp:BoundField DataField="NombreBeneficiarioTipoId" HeaderText="Tipo" />
                                        <asp:BoundField DataField="NombreCompleto" HeaderText="Nombres" />
                                        <asp:BoundField DataField="ApellidoCompleto" HeaderText="Apellidos" />
                                        <asp:BoundField DataField="Parentesco" HeaderText="Parentesco" />   
                                        <asp:TemplateField HeaderText="" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle CssClass="bg-primary text-sm" />
                                </asp:GridView>
                                </div>
                            </div>
                        </div>
                         <div class="card-footer">
                             <asp:Label ID="lblMensaje" runat="server" Text="" CssClass="text-sm text-danger text-bold text-uppercase"></asp:Label>
                           <asp:Button ID="btnDatosBasicos" runat="server" Text="DATOS BÁSICOS" CausesValidation="false" CssClass="btn btn-dark btn-sm btn-block" OnClick="btnDatosBasicos_Click" />
                            <%--<asp:Button ID="btnRegistrarAfiliacion" runat="server" Text="REGISTRAR AFILIACIÓN"
                                    CssClass="btn btn-success btn-sm btn-block" data-toggle="modal" data-target="#myModal"/>--%>
                             <button type="button" class="btn btn-success btn-sm btn-block" data-toggle="modal" data-target="#myModal">REGISTRAR INFORMACIÓN</button>
                        </div>
                    </div>
                    </asp:Panel>
               <%-- </ContentTemplate>
            </asp:UpdatePanel>--%>
        </div>
    </div>
   
     <script type="text/javascript">
         $("#<%=txtOcupacion.ClientID%>").autocomplete({
             source: function (request, response) {
                 /*Aquí se configura el origen de datos*/
                 $.ajax({
                     type: 'POST',
                     url: "../../Pages/sat.aspx/BuscarOcupacionCaptura",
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


    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel"
        aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <%--<button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>--%>
                    <h2 class="modal-title text-bold" id="myModalLabel">
                      Confirmar Registro       Confirmar Registro</h2>
                      <%--<br />
                      <asp:Label ID="lbl1" runat="server" CssClass="text-bold text-green" ></asp:Label><br />
                      <asp:Label ID="lbl2" runat="server" CssClass="text-bold text-orange" ></asp:Label>--%>
                </div>
                <div class="modal-body">
                   ¿Realmente desea registrar el formulario?
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cerrar</button>
                    <%-- <asp:Button ID="Button1" runat="server" Text="Cerrar" CausesValidation="false" ata-dismiss="modal"
                       CssClass="btn btn-default" />--%>

                    <asp:Button ID="btnContinuar" runat="server" Text="Continuar" ValidationGroup="Registro"
                       CssClass="btn btn-success" OnClick="btnContinuar_Click" />
                    
                </div>
            </div>
        </div>
    </div>


    <div class="modal fade" id="myModalDif" tabindex="-1" role="dialog" data-backdrop="static" aria-labelledby="myModalLabel"
        aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title text-bold" id="myModalLabel"> DETALLE DIFERENCIAS DE CAPTURA</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>                    
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-md-6  col-lg-6">
                        <div class="alert alert-info alert-dismissible">                         
                          <h5><i class="icon fas fa-info"></i> <asp:Label ID="lblCp1" runat="server" CssClass="text-bold" ></asp:Label></h5>
                          <asp:Label ID="lbl1" runat="server"></asp:Label>
                        </div>
                        </div>
                        <div class="col-md-6  col-lg-6">
                        <div class="alert alert-warning alert-dismissible">                         
                          <h5><i class="icon fas fa-info"></i> <asp:Label ID="lblCp2" runat="server" CssClass="text-bold" ></asp:Label></h5>
                          <asp:Label ID="lbl2" runat="server" ></asp:Label>
                        </div>   
                        </div>
                    </div>
                    <div class="row">
                    <div class="col-md-12  col-lg-12">
                       <asp:GridView ID="grdDiferencias" runat="server" CssClass="table table-bordered table-hover table-responsive-sm table-sm" Font-Size="12px"
                            GridLines="Both" AutoGenerateColumns="false" Width="100%" >
                        <Columns>
                            <asp:BoundField DataField="Campo" HeaderText="Campo" />
                            <asp:BoundField DataField="Captura1" HeaderText="CAPTURA 1" HeaderStyle-BackColor="#17a2b8" HeaderStyle-CssClass="text-center"  />
                            <asp:BoundField DataField="Captura2" HeaderText="CAPTURA 2" HeaderStyle-BackColor="#ffc107" HeaderStyle-CssClass="text-center" />
                        </Columns>
                        <HeaderStyle CssClass="bg-red" />
                    </asp:GridView> 
                   </div>
                        </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cerrar</button>                                        
                </div>
            </div>
        </div>
    </div>
</asp:Content>

