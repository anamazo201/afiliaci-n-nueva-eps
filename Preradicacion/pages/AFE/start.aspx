<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="start.aspx.cs" Inherits="master_Default" %>

<%@ Register Src="../../controls/AFE/ctrDireccion.ascx" TagName="ctrDireccion" TagPrefix="uc1" %>
<%@ Register Src="../../controls/AFE/ctrContacto.ascx" TagName="ctrContacto" TagPrefix="uc2" %>
<%@ Register Src="../../controls/AFE/ctrModalAfiliacion.ascx" TagName="ctrModalAfiliacion" TagPrefix="uc3" %>

<%@ Register Src="../../controls/MessageAlert.ascx" TagName="MessageAlert" TagPrefix="uc5" %>
<%@ Register Src="../../controls/AFE/ctrTitle.ascx" TagName="ctrTitle" TagPrefix="uc6" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <%--mostrar el modal cuando se carga correctamente--%>
    <%-- <script type="text/javascript">
        function mostrarPdfModal(url) {
            $("#iframePdf").attr("src", url);
            $("#pdfModal").modal("show");
        }
    </script>--%>

    <%--Mostrar el loading de espera--%>
    <script type="text/javascript">
        function mostrarLoading() {
            document.getElementById("loadingPanel").style.display = "block";
        }
    </script>

    <%--Mostrar el loading de espera--%>
    <script type="text/javascript">
        function mostrarLoadingEspera() {
            document.getElementById("loadingPanelEspera").style.display = "block";
        }
    </script>

    <style>
        .info-box1 {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 1rem;
            border: 1px solid #bee5eb;
            background: #e2f3f5;
            border-radius: .5rem;
            /*margin-top: 1rem;*/
        }

            .info-box1 .question {
                flex: 1;
            }

            .info-box1 .options {
                /* sólo para centrar verticalmente el RadioButtonList */
                display: flex;
                align-items: center;
            }

        /* estiliza el RadioButtonList: los input y sus labels */
        .replicar-list input[type=radio] {
            margin-right: .25rem;
        }

        .replicar-list label {
            margin-right: 1rem;
            /* opcional: cursor pointer para clickable */
            cursor: pointer;
        }

        .card {
            border-radius: 10px;
        }

        @media (max-width: 576px) {
            .card {
                margin: 10px;
            }
        }

        .texto-info-importante {
            font-size: 20px;
            line-height: 1.5;
            color: #212529;
        }
        .panel-afiliacion {
            margin-top: 60px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc6:ctrTitle ID="ctrTitle1" runat="server" />


    <uc5:MessageAlert ID="MessageAlert1" runat="server" />
    <%--<div class="work-area declaraciones-container">
        <uc7:ctrDeclaAutorizaciones ID="ctrDeclaAutorizaciones1" runat="server" />
    </div>--%>
    <div class="container-fluid">
        <div class="row justify-content-center align-items-center">
            <div class="col-12 col-sm-10 col-md-8 col-lg-6 col-xl-5">                
                <asp:Panel ID="pnlPaso1" runat="server" CssClass="panel-afiliacion">
                    <div class="card shadow-sm border-0">
                        <div class="card-header bg-primary text-white">
                            <h3 class="card-title text-bold">RADICACIÓN DE AFILIACIÓN Y/O NOVEDADES - DATOS COTIZANTE
                            </h3>
                        </div>
                        <div class="card-body">
                            <%--<h4 class="font-weight-bold text-center"></h4>--%>
                            <div class="row">
                                <div class="col-md-4 col-lg-4">
                                    <div class="form-group">
                                        <label class="control-label">
                                            Tipo Documento                             
                                        </label>
                                        <span class="text-danger">*</span>
                                        <asp:DropDownList ID="drpTipoDocumentoCot" runat="server" CssClass="form-control ddlTipoDoc" onchange="onChangeTipoDocumento(this)">
                                        </asp:DropDownList>
                                        <%--<asp:RequiredFieldValidator ID="rfvTipoDoc" runat="server" Display="Dynamic" CssClass="text-red text-xs" InitialValue="-1"
                                                ErrorMessage="Fecha vacia" ControlToValidate="drpTipoDocumentoCot"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div>
                                <div class="col-md-4 col-lg-4">
                                    <div class="form-group">
                                        <label class="control-label">No.Documento</label><span class="text-danger"> *</span>
                                        <asp:TextBox ID="txtNoDocumento" runat="server" CssClass="form-control" Text="" AutoComplete="off" onkeypress="return validarNoDocumento(event, this)"
                                            oninput="limpiarNoDocumento(this)"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4 col-lg-4">
                                    <div class="form-group">
                                        <label class="control-label">Fecha Nacimiento </label>
                                        <span class="text-danger">*</span>
                                        <div class="input-group">
                                            <div class="input-group-prepend">
                                                <span class="input-group-text">
                                                    <i class="far fa-calendar-alt"></i>
                                                </span>
                                            </div>
                                            <asp:TextBox ID="txtFNacimiento" runat="server" placeholder="dd/mm/aaaa" CssClass="form-control" MaxLength="10" AutoComplete="Off" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6 col-lg-6" id="rwTipoAfiliacion" runat="server" visible="false">
                                    <div class="form-group">
                                        <label class="control-label">
                                            Tipo Afiliación ó Novedad                             
                                        </label>
                                        <span class="text-danger">*</span>
                                        <asp:DropDownList ID="drpTipoAfiliacion" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-6 col-lg-6" id="rwTraslado" runat="server" visible="false">
                                    <div class="form-group">
                                        <label class="control-label">¿Aplica para un traslado?</label>
                                        <span class="text-danger">*</span>
                                        <asp:DropDownList ID="drpAplicatraslado" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="drpAplicatraslado_SelectedIndexChanged">
                                            <asp:ListItem Text="No" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Traslado mismo régimen" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Traslado diferente régimen" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="rwEpsAnterior" runat="server" visible="false">
                                <div class="col-md-12 col-lg-12">
                                    <label class="control-label">Eps Anterior</label>
                                    <span class="text-danger">*</span>
                                    <asp:DropDownList ID="drpEpsAnterior" runat="server" CssClass="form-control">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-12 col-lg-12 mt-2 mb-2">
                                    <label class="control-label">Causal excepción</label>                                  
                                    <asp:DropDownList ID="drpCausalExcepcion" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Unificación del grupo familiar" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Cobertura geográfica" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="Ninguna" Value="3" Selected="True"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <asp:Panel ID="rwAnexos" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col-md-12 col-lg-12">
                                        <label class="control-label">Documento Identificación</label><span class="text-danger"> *</span>
                                        <asp:FileUpload ID="FileAfiliado" runat="server" CssClass="file-input-shadow" />
                                        <small class="Sub-heading text-muted text-md">Extensión permitida (.pdf)</small>
                                    </div>
                                </div>
                                <asp:Panel ID="rwDocumentoDnp" runat="server" Visible="false">
                                    <div class="row">
                                        <div class="col-md-12 col-lg-12">
                                            <label class="control-label">Documento DNP</label><span class="text-danger"> *</span>
                                            <asp:FileUpload ID="FileDnp" runat="server" CssClass="file-input-shadow" />
                                            <small class="Sub-heading text-muted text-md">Extensión permitida (.pdf)</small>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </asp:Panel>

                            <div class="col-md-12 col-lg-12 info-box info-box-info align-items-center" id="pnlResult" runat="server" visible="false">
                                <asp:LinkButton ID="lnkVerPDF" runat="server" Text="Ver documento cargado" CssClass="btn btn-link" />

                                <asp:Image ID="imgCheck" runat="server" ImageUrl="~/dist/img/check.png" Width="32" />
                                <asp:Literal ID="litErrorArchivo" runat="server" />
                            </div>
                            <div class="row">
                                <asp:Literal ID="lstErrors" runat="server" />
                            </div>

                        </div>
                        <div class="card-footer">
                            <%--<asp:Button ID="btnValidarTipoAfiliacion" runat="server" Text="Validar Tipo Afiliacion" Visible="false"
                                    CssClass="btn btn-danger btn-block" OnClick="btnValidarTipoAfiliacion_Click" OnClientClick="mostrarLoading();" />--%>
                            <asp:Button ID="btnValidarCotizante" runat="server" Text="VALIDAR COTIZANTE"
                                CssClass="btn btn-success btn-block" OnClick="btnValidarCotizante_Click" OnClientClick="mostrarLoadingEspera();" />
                            <asp:Button ID="btnCargarAnexos" runat="server" Text="CARGAR ANEXOS" Visible="false"
                                CssClass="btn btn-danger" OnClientClick="mostrarLoading();" OnClick="btnCargarAnexos_Click" />
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo Proceso" Visible="false"
                                CssClass="btn btn-outline-secondary" OnClick="btnNuevo_Click" />

                            <asp:Button ID="btnContinuar" runat="server" Text="CONTINUAR" Visible="false"
                                CssClass="btn btn-info btn-block" data-next="pnlPaso2" OnClick="btnContinuar_Click" />
                        </div>
                    </div>
                </asp:Panel>
            
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlPaso2" runat="server" Visible="false" CssClass="panel-afiliacion">
        <div class="container-fluid">
            <div class="row justify-content-center mt-5 mb-4">
                <div class="col-12 col-sm-10 col-md-8 col-lg-6 col-xl-5">
                    <div class="card shadow-sm border-0">
                        <div class="card-header bg-primary text-white">
                            <h5 class="mb-0 text-uppercase">Diligenciamiento datos tipo cotizante
                            </h5>
                        </div>
                        <%-- VALIDACIÓN DATOS DE CONTACTO - COTIZANTE--%>
                        <div class="card-body">
                            <asp:Panel ID="pnlSubsidiado" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col-md-12 col-lg-12">
                                        <fieldset class="info-box1">
                                            <b>¿Aplica para Contribución Solidaría?</b>
                                            <div class="options">
                                                <asp:RadioButtonList ID="rblAgregarBeneficiario" runat="server"
                                                    RepeatDirection="Horizontal" RepeatLayout="Flow"
                                                    CssClass="replicar-list">
                                                    <asp:ListItem Text="SI" Value="Si" />
                                                    <asp:ListItem Text="NO" Value="No" />
                                                </asp:RadioButtonList>
                                            </div>
                                        </fieldset>
                                    </div>
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="pnlTipoCotizante" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col-md-12 col-lg-12">
                                        <div class="form-group">
                                            <label class="control-label">Tipo Cotizante</label>
                                            <asp:DropDownList ID="drpTipoCotizante" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpTipoCotizante_SelectedIndexChanged">
                                                <asp:ListItem Text="Independiente" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Pensionado" Value="2"></asp:ListItem>
                                                <asp:ListItem Text="Dependiente" Value="3"></asp:ListItem>
                                                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-red text-xs" InitialValue="-1" ValidationGroup="Registro"
                                                ErrorMessage="Tipo cotizante vacio" ControlToValidate="drpTipoCotizante"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                
                                <div id="rwInternoMedicina" runat="server" visible="false" class="mt-1">
                                    <div class="col-md-12 col-lg-12">
                                        <div class="form-group">
                                            <label class="control-label">Es Interno de Medicina</label>
                                            <span class="text-danger">*</span>
                                            <asp:DropDownList ID="drpInternoMedicina" runat="server" CssClass="form-control">
                                                <asp:ListItem Text="Si" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="No" Value="0"></asp:ListItem>                                                
                                                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" CssClass="text-red" InitialValue="-1" ValidationGroup="DatosEmpresa"
                                                            ErrorMessage="Seleccione Si o No." ControlToValidate="drpInternoMedicina"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>

                                <div id="rwFechaNovedad" runat="server" visible="false" class="mt-1">
                                    <div class="col-md-12 col-lg-12">
                                        <div class="form-group">
                                            <label class="control-label">Fecha de ingreso o Inicio de relación laboral</label>
                                            <span class="text-danger">*</span>
                                            <div class="input-group">
                                                <div class="input-group-prepend">
                                                    <span class="input-group-text">
                                                        <i class="far fa-calendar-alt"></i>
                                                    </span>
                                                </div>
                                                <asp:TextBox ID="txtFechaNovedad" runat="server" placeholder="dd/mm/aaaa" CssClass="form-control" MaxLength="10" AutoComplete="Off" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="row col-md-12 col-lg-12 mt-3">
                                    <asp:Literal ID="lstErrors2" runat="server" />
                                </div>
                                <div class="row" id="rwDatosEmpresa" runat="server" visible="false">
                                    <div class="col-md-12 col-lg-12">
                                        <div class="card card-dark">
                                            <div class="card-header">
                                                <h3 class="card-title">
                                                    <i class="fas fa-user-edit"></i>
                                                    Identificación de la Empresa
                                                </h3>
                                            </div>
                                            <div class="card-body">
                                                <div class="row">
                                                    <div class="col-md-7 col-lg-7">
                                                        <div class="form-group">
                                                            <label class="control-label">Tipo Documento</label>
                                                            <asp:DropDownList ID="drpTipoDocumentoEmpresa" runat="server" CssClass="form-control">
                                                                <asp:ListItem Text="Independiente" Value="1"></asp:ListItem>
                                                                <asp:ListItem Text="Pensionado" Value="2"></asp:ListItem>
                                                                <asp:ListItem Text="Dependiente" Value="3"></asp:ListItem>
                                                                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" CssClass="text-red text-xs" InitialValue="-1" ValidationGroup="continuarTC"
                                                                ErrorMessage="Tipo cotizante vacio" ControlToValidate="drpTipoDocumentoEmpresa"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-5 col-lg-5">
                                                        <label class="control-label">No.Documento</label>
                                                        <div class="input-group">
                                                            <asp:TextBox ID="txtDocumentoEmpresa" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                                                            <span class="input-group-btn">
                                                                <asp:Button ID="btnValidaEmpresa" runat="server" Text="..." CssClass="btn btn-info btn-flat" OnClick="btnValidaEmpresa_Click" />
                                                            </span>
                                                        </div>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="continuarTC"
                                                            ErrorMessage="No. Documento vacio" ControlToValidate="txtDocumentoEmpresa"></asp:RequiredFieldValidator>
                                                    </div>

                                                </div>
                                                <div class="row">
                                                    <div class="col-md-5 col-lg-5">
                                                        <div class="form-group">
                                                            <asp:Label ID="lblRazonSocial" runat="server" Text="" CssClass="form-control text-bold text-success text-uppercase text-xs"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-7 col-lg-7">
                                                        <%--<asp:Label ID="lblEmail" runat="server" Text="" CssClass="text-primary text-bold text-uppercase text-md text-center"></asp:Label>--%>
                                                        <div class="input-group">
                                                            <div class="input-group-prepend">
                                                                <span class="input-group-text">
                                                                    <i class="far fa-envelope fa-fw"></i>
                                                                </span>
                                                            </div>
                                                            <asp:TextBox ID="txtCorreoEmpleador" runat="server" CssClass="form-control" AutoComplete="off" placeholder="name@correo.com"></asp:TextBox>
                                                        </div>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="DatosEmpresa"
                                                            ErrorMessage="Correo vacio" ControlToValidate="txtCorreoEmpleador" SetFocusOnError="true"></asp:RequiredFieldValidator>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ToolTip="Formato correo invalido"
                                                            ControlToValidate="txtCorreoEmpleador" Display="Dynamic" ErrorMessage="Formato invalido"
                                                            SetFocusOnError="True" CssClass="text-danger text-md" ValidationGroup="DatosEmpresa"
                                                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"> </asp:RegularExpressionValidator>
                                                    </div>
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </div>
                                <div class="row" id="rwAnexoPensionado" runat="server" Visible="false">
                                    <div class="col-md-12 col-lg-12">
                                        <label class="control-label">Resolución pensional o colilla de pago de la pensión</label><span class="text-danger"> *</span>
                                        <asp:FileUpload ID="FilePension" runat="server" CssClass="file-input-shadow" />
                                        <small class="Sub-heading text-muted text-md">Extensión permitida (.pdf)</small>
                                    </div>
                                </div>
                                <%--Datos del Independiente--%>
                                <div class="row" id="rwDatosIndependiente" runat="server" visible="false">
                                    <div class="col-md-12 col-lg-12">
                                        <div class="card card-success">
                                            <div class="card-header">
                                                <h3 class="card-title">
                                                    <i class="fas fa-user-check"></i>
                                                    Datos Independiente
                                                </h3>
                                            </div>
                                            <div class="card-body">
                                                <div class="row">
                                                    <div class="col-md-6 col-lg-6">
                                                        <div class="form-group">
                                                            <label class="control-label">Posee vivienda propia</label>
                                                            <span class="text-danger">*</span>
                                                            <asp:DropDownList ID="drpViviendaPropia" runat="server" CssClass="form-control">
                                                                <asp:ListItem Text="Si" Value="Si"></asp:ListItem>
                                                                <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                                                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" CssClass="text-red" InitialValue="-1" ValidationGroup="DatosEmpresa"
                                                                ErrorMessage="Vivienda propia vacia" ControlToValidate="drpViviendaPropia"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-6 col-lg-6">
                                                        <div class="form-group">
                                                            <label class="control-label">Productor agropecuario</label>
                                                            <span class="text-danger">*</span>
                                                            <asp:DropDownList ID="drpProductorAgro" runat="server" CssClass="form-control">
                                                                <asp:ListItem Text="Si" Value="Si"></asp:ListItem>
                                                                <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                                                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" CssClass="text-red" InitialValue="-1" ValidationGroup="DatosEmpresa"
                                                                ErrorMessage="Productor agropecuario vacio" ControlToValidate="drpProductorAgro"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-12 col-lg-12">
                                                        <div class="form-group">
                                                        <label class="control-label">Nivel escolaridad</label>
                                                        <span class="text-danger">*</span>
                                                        <asp:DropDownList ID="drpNivelEscolaridad" runat="server" CssClass="form-control">
                                                            <asp:ListItem Text="Preescolar" Value="1"></asp:ListItem>
                                                            <asp:ListItem Text="Básico Primaria" Value="2"></asp:ListItem>
                                                            <asp:ListItem Text="Secundaria" Value="3"></asp:ListItem>
                                                            <asp:ListItem Text="Media académica o clásica (bachillerato básico)" Value="4"></asp:ListItem>
                                                            <asp:ListItem Text="Media técnica (bachillerato básico)" Value="5"></asp:ListItem>
                                                            <asp:ListItem Text="Tecnológica" Value="6"></asp:ListItem>
                                                            <asp:ListItem Text="Técnica Profesional" Value="7"></asp:ListItem>
                                                            <asp:ListItem Text="Normalista" Value="8"></asp:ListItem>
                                                            <asp:ListItem Text="Profesional" Value="9"></asp:ListItem>
                                                            <asp:ListItem Text="Especialización" Value="10"></asp:ListItem>
                                                            <asp:ListItem Text="Maestría" Value="11"></asp:ListItem>
                                                            <asp:ListItem Text="Doctorado" Value="12"></asp:ListItem>
                                                            <asp:ListItem Text="Ninguno" Value="13"></asp:ListItem>
                                                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" Display="Dynamic" CssClass="text-red" InitialValue="-1" ValidationGroup="DatosEmpresa"
                                                            ErrorMessage="Seleccionar nivel escolaridad" ControlToValidate="drpNivelEscolaridad"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-12 col-lg-12">
                                                        <div class="form-group">
                                                            <label class="control-label">Posición ocupacional</label>
                                                            <span class="text-danger">*</span>
                                                            <asp:DropDownList ID="drpPosicionOcupacional" runat="server" CssClass="form-control">
                                                                <asp:ListItem Text="Patrón/Empleador" Value="1"></asp:ListItem>
                                                                <asp:ListItem Text="Contratista" Value="2"></asp:ListItem>
                                                                <asp:ListItem Text="Trabaja por su cuenta" Value="3"></asp:ListItem>
                                                                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" CssClass="text-red" InitialValue="-1" ValidationGroup="DatosEmpresa"
                                                                ErrorMessage="Seleccionar posición ocupacional" ControlToValidate="drpPosicionOcupacional"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <%--<div class="col-md-6 col-lg-6">
                                                        <div class="form-group">
                                                            <label class="control-label">F.Inicio contrato</label>
                                                            <span class="text-danger">*</span>
                                                            <div class="input-group">
                                                                <div class="input-group-prepend">
                                                                    <span class="input-group-text">
                                                                        <i class="far fa-calendar-alt"></i>
                                                                    </span>
                                                                </div>
                                                                <asp:TextBox ID="txtFInicioContrato" runat="server" placeholder="dd/mm/aaaa" CssClass="form-control" MaxLength="10" AutoComplete="Off" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>
                                                            </div>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" CssClass="text-red" ValidationGroup="DatosEmpresa"
                                                                ErrorMessage="F.Inicio vacia" ControlToValidate="txtFInicioContrato"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>--%>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>

                        </div>

                        <div class="card-footer">
                            <asp:Button ID="btnContinuarValidaDatos" runat="server" Text="Continuar" ValidationGroup="DatosEmpresa"
                                class="btn btn-info" Visible="false" OnClick="btnContinuarValidaDatos_Click" />
                            <asp:Button ID="btnNuevoProceso" runat="server" Text="Nuevo Proceso" CausesValidation="false"
                                CssClass="btn btn-outline-secondary" OnClick="btnNuevoProceso_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
    <!-- Modal Bootstrap para previsualizar el PDF -->

    <div id="loadingPanel" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background-color: rgba(232,232,232,0.6); z-index: 9999;">
        <div style="position: absolute; top: 40%; left: 50%; transform: translate(-50%, -50%);">
            <div style="background-color: #fff; border: 1px solid #ccc; padding: 30px 40px; border-radius: 8px; box-shadow: 0 0 15px rgba(0,0,0,0.2); text-align: center;">
                <div class="spinner-border text-primary" style="width: 3rem; height: 3rem;" role="status"></div>
                <p style="margin-top: 15px; font-size: 18px; font-weight: bold; color: #333;">Validando Extracción de Datos...</p>
            </div>
        </div>
    </div>

    <%--Esperar--%>
    <div id="loadingPanelEspera" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background-color: rgba(232,232,232,0.6); z-index: 9999;">
        <div style="position: absolute; top: 40%; left: 50%; transform: translate(-50%, -50%);">
            <div style="background-color: #fff; border: 1px solid #ccc; padding: 30px 40px; border-radius: 8px; box-shadow: 0 0 15px rgba(0,0,0,0.2); text-align: center;">
                <div class="spinner-border text-primary" style="width: 3rem; height: 3rem;" role="status"></div>
                <p style="margin-top: 15px; font-size: 18px; font-weight: bold; color: #333;">Validando Tipo Afiliación...</p>
            </div>
        </div>
    </div>

    <uc3:ctrModalAfiliacion ID="ctrModalAfiliacion1" runat="server" />

    <div class="modal fade" id="modalDocs" tabindex="-1" role="dialog" aria-labelledby="modalDocsLabel" aria-hidden="true">
        <div class="modal-dialog modal-xl modal-dialog-scrollable" role="document">
            <div class="modal-content border-0 shadow-lg rounded-lg">
                <div class="modal-header bg-primary text-white">
                    <h5 class="modal-title" id="modalDocsLabel">Documentos del cotizante</h5>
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


    <%--<script type="text/javascript">

        // Tipos que permiten ALFANUMÉRICO
        const TIPOS_ALFANUM = [1, 4, 6, 7]; // AS, CE, ME, PA

        function obtenerTipoDocumento(txt) {

            // Subimos hasta la fila Bootstrap
            const fila = txt.closest('.row');
            if (!fila) return 0;

            // Buscamos el dropdown dentro de la misma fila
            const ddl = fila.querySelector('.ddlTipoDoc');
            if (!ddl || !ddl.value) return 0;

            return parseInt(ddl.value);
        }

        function validarNoDocumento(evt, txt) {

            const idTipo = obtenerTipoDocumento(txt);
            console.log('idTipo:', idTipo); // DEBUG

            const key = evt.key;
            const code = evt.keyCode || evt.which;

            // Teclas permitidas (navegación / edición)
            if (
                code === 8 || code === 9 || code === 13 ||
                code === 37 || code === 39 || code === 46 ||
                evt.ctrlKey || evt.metaKey
            ) return true;

            // Alfanumérico
            if (TIPOS_ALFANUM.includes(idTipo)) {
                return /^[a-zA-Z0-9]$/.test(key);
            }

            // Solo números
            return /^[0-9]$/.test(key);
        }

        function limpiarNoDocumento(txt) {

            const idTipo = obtenerTipoDocumento(txt);

            if (TIPOS_ALFANUM.includes(idTipo)) {
                txt.value = txt.value.replace(/[^a-zA-Z0-9]/g, '').toUpperCase();
            } else {
                txt.value = txt.value.replace(/[^0-9]/g, '');
            }
        }

    </script>--%>
</asp:Content>
