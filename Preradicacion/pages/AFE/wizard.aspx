<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="wizard.aspx.cs" Inherits="master_Default" %>

<%@ Register Src="~/controls/AFE/ctrTramite.ascx" TagPrefix="uc1" TagName="ctrTramite" %>
<%@ Register src="../../controls/AFE/ctrDatosBasicos.ascx" tagname="ctrDatosBasicos" tagprefix="uc2" %>

<%@ Register src="../../controls/Message.ascx" tagname="Message" tagprefix="uc3" %>
<%@ Register src="../../controls/MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc6" %>

<%@ Register src="../../controls/AFE/ctrTitle.ascx" tagname="ctrTitle" tagprefix="uc7" %>

<%@ Register src="../../controls/AFE/ctrDeclaAutorizaciones.ascx" tagname="ctrDeclaAutorizaciones" tagprefix="uc8" %>

<%@ Register src="../../controls/AFE/ctrfirma.ascx" tagname="ctrfirma" tagprefix="uc9" %>

<%--<%@ Register src="../../controls/AFE/ctrDatosComplementarios.ascx" tagname="ctrDatosComplementarios" tagprefix="uc3" %>--%>

<%@ Register src="../../controls/AFE/ctrGrupoFamiliar.ascx" tagname="ctrGrupoFamiliar" tagprefix="uc4" %>

<%@ Register src="../../controls/AFE/ctrContacto.ascx" tagname="ctrContacto" tagprefix="uc5" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <%--<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />--%>
    <link href="../../dist/css/adminlte.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css">
    <script>
        function updateWizardSteps(stepIndex) {
            for (let i = 1; i <= 7; i++) {
                let step = document.getElementById('step' + i);
                if (i === stepIndex) {
                    step.classList.remove('step-inactive');
                    step.classList.add('step-active');
                } else {
                    step.classList.remove('step-active');
                    step.classList.add('step-inactive');
                }
            }
        }

        // Muestra el paso correcto al recargar
        <%--window.onload = function () {
            var stepIndex = <%= WizardView.ActiveViewIndex + 1 %>;
            updateWizardSteps(stepIndex);
        }--%>
    </script>

    <style>
        .wizard-step {
             padding: 10px;
            margin-bottom: 5px;
            font-weight: bold;
            color: white;
            background-color: #6c757d;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

        .step-active {
            background-color: #28a745; /* verde */
        }

        .step-inactive {
            background-color: #6c757d; /* gris */
        }

        .wizard-content {
            border: 1px solid #ccc;
            padding: 20px;
        }

        .hidden {
            display: none;
        }

        .badge {
            min-width: 45px;
            text-align: center;
            font-size: 0.9rem;
            font-weight: bold;
            padding: 5px 8px;
        }
        .main-content { margin-top:0px; margin-left:0px; height:calc(100vh - 56px); display:flex; flex-direction:column; }
        .viewer-header { background:#fff; border-bottom:1px solid #dee2e6; padding:1rem; display:flex; justify-content:space-between; align-items:center; }
        .viewer-body { flex:1; position:relative; }
        .viewer-body iframe { position:absolute; top:0; left:0; width:100%; height:100%; border:none; }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <%--<div class="pt-1"></div>
    <div class="callout callout-info">
        <h4 class="text-bold text-info">SISTEMA DIGITAL DE AFILIACIÓN Y NOVEDAD ELECTRÓNICA</h4>
    </div>--%>
    <uc7:ctrTitle ID="ctrTitle1" runat="server" />
    
    <uc3:Message ID="Message1" runat="server" />
    <uc6:MessageAlert ID="MessageAlert1" runat="server" />
    <div class="mt-2">
        <div class="row col-md-12">           
            <!-- Lado izquierdo: pasos -->
            <div class="col-md-3">
                <div id="step1" runat="server" class="wizard-step"> I. Datos del Trámite                     
                   <%-- <span class="badge badge-primary float-right" id="badge1" runat="server"></span>--%></div>
                <div id="step2" runat="server" class="wizard-step">II. Datos Básicos de Identificación 
                    <%--<span class="badge badge-primary float-right" id="badge2" runat="server">0%</span>--%></div>
                <div id="step3" runat="server" class="wizard-step">III. Datos Complementarios 
                    <%--<span class="badge badge-primary float-right" id="badge3" runat="server">0%</span>--%></div>
                <div id="step4" runat="server" class="wizard-step">IV. Datos Grupo Familiar
                    <%--<span class="badge badge-primary float-right" id="badge4" runat="server">0%</span>--%></div>
                <div id="step5" runat="server" class="wizard-step">V. Datos del Empleador
                    <%--<span class="badge badge-primary float-right" id="badge5" runat="server">0%</span>--%></div>
                <div id="step6" runat="server" class="wizard-step">B. Reporte de Novedades
                    <%--<span class="badge badge-primary" id="badge6" runat="server">0%</span>--%></div>
                <div id="step7" runat="server" class="wizard-step">VII. DECLARACIONES Y AUTORIZACIONES
                    <%--<span class="badge badge-primary float-right" id="badge7" runat="server">0%</span>--%></div>
            </div>

            <!-- Centro: contenido -->
            <div class="col-md-9">
                <asp:MultiView ID="WizardView" runat="server" ActiveViewIndex="0">
                    <asp:View ID="View1" runat="server">                        
                        <div class="card card-info card-outline">
                            <div class="card-header">
                                <h3 class="card-title">
                                    <i class="fas fa-edit"></i> Datos del Trámite
                                </h3>
                            </div>
                            <div class="card-body">
                                <uc1:ctrTramite runat="server" ID="ctrTramite1" />
                            </div>
                            <div class="card-footer">
                                <asp:Button ID="btnNext1" runat="server" Text="Siguiente" CssClass="btn btn-success" OnClick="btnNext1_Click" />
                            </div>
                        </div>
                    </asp:View>                    

                    <asp:View ID="View2" runat="server">
                        <div class="card card-info card-outline">
                            <div class="card-header">
                                <h3 class="card-title">
                                    <i class="fas fa-edit"></i>Datos Básicos de Identificación Cotizante o Cabeza de Familia </h3>
                            </div>
                            <div class="card-body">
                                <uc2:ctrDatosBasicos ID="ctrDatosBasicos1" runat="server" />                        
                            </div>
                            <div class="card-footer">
                                <asp:Button ID="btnBack1" runat="server" Text="Atrás" CssClass="btn btn-outline-secondary" OnClick="btnBack1_Click" />
                                <asp:Button ID="btnNext2" runat="server" Text="Siguiente" CssClass="btn btn-success" OnClick="btnNext2_Click" ValidationGroup="CabezaGrupoFamiliar" />
                            </div>
                        </div>
                    </asp:View>
                        
                    <asp:View ID="View3" runat="server">
                       <%-- <h5>¡Estás en el paso 3!</h5>--%>
                        <div class="card card-info card-outline" style="width: 100%" >
                            <div class="card-header">
                                <h3 class="card-title"><i class="fas fa-edit"></i> Diligenciamiento de Datos Complementarios
                                </h3>
                            </div>                            
                            <%-- VALIDACIÓN DATOS DE CONTACTO - COTIZANTE--%>
                            <div class="card-body">
                                <uc5:ctrContacto ID="ctrContacto1" runat="server" />
                            </div>
                            <div class="card-footer">
                                <asp:Button ID="btnBack2" runat="server" Text="Atrás" CssClass="btn btn-outline-secondary" OnClick="btnBack2_Click" />
                                <asp:Button ID="btnNext3" runat="server" Text="Siguiente" CssClass="btn btn-success" OnClick="btnNext3_Click" ValidationGroup="Datoscomplementarios" />
                            </div>
                        </div>                 
                    </asp:View>

                    <asp:View ID="View4" runat="server">
                        <uc4:ctrGrupoFamiliar ID="ctrGrupoFamiliar1" runat="server" />
                        <asp:Button ID="btnBack3" runat="server" Text="Atrás" CssClass="btn btn-outline-secondary" OnClick="btnBack3_Click" />
                        <asp:Button ID="btnNext4" runat="server" Text="Siguiente" CssClass="btn btn-success" OnClick="btnNext4_Click" />
                    </asp:View>
                    <asp:View ID="View5" runat="server">
                        <h2>Resumen</h2>
                        <asp:Button ID="btnBack4" runat="server" Text="Atrás" CssClass="btn btn-outline-secondary"  />
                        <asp:Button ID="btnFinish" runat="server" Text="Finalizar" CssClass="btn btn-primary" />
                    </asp:View>
                    <asp:View ID="View6" runat="server">
                        <h2>Resumen</h2>
                        <asp:Button ID="Button1" runat="server" Text="Atrás" CssClass="btn btn-outline-secondary"  />
                        <asp:Button ID="Button2" runat="server" Text="Finalizar" CssClass="btn btn-primary" />
                    </asp:View>
                    <asp:View ID="View7" runat="server">
                        <%--Declaraciones y Autorizaciones--%>
                        <div class="card card-info card-outline">
                            <div class="card-header">
                                <h3 class="card-title">
                                    <i class="fas fa-edit"></i>Declaraciones y Autorizaciones </h3>
                            </div>
                            <div class="card-body">
                                <uc8:ctrDeclaAutorizaciones ID="ctrDeclaAutorizaciones1" runat="server" />
                            </div>
                            <div class="card-footer">                   
                                <asp:Button ID="btnBack5" runat="server" Text="Atrás" CssClass="btn btn-outline-secondary" OnClick="btnBack5_Click"  />
                                <asp:Button ID="btnNext6" runat="server" Text="Siguiente" CssClass="btn btn-primary" OnClick="btnNext6_Click" />
                            </div>
                        </div>
                    </asp:View>
                    <asp:View ID="View8" runat="server">
                        <asp:Panel ID="pnlGenerarAE" runat="server">
                           <div class="container d-flex justify-content-center align-items-center" style="min-height: 60vh;">
                                <div class="text-center bg-white p-5 rounded shadow" style="max-width: 520px; width:100%;">
                                    <!-- Ícono de documento con borde verde (Bootstrap Icons) -->
                                    <div class="mb-3">
                                        <span class="d-inline-flex align-items-center justify-content-center rounded-circle" style="width:80px; height:80px; background:#eaf8ee; border:3px solid #2e7d32;">
                                            <i class="bi bi-file-earmark-arrow-up" style="font-size: 2.5rem; color:#2e7d32;"></i>
                                        </span>
                                    </div>
                                    <h3 class="fw-bold mb-2">¡Afiliación lista para Generar!</h3>
                                    <p class="mb-4">
                                        ¡Tu solicitud de afiliación está completa y lista para ser enviada!<br />
                                        Por favor, pulsa el siguiente botón para previsualizar el Formulario Digital:
                                    </p>
                                    <asp:Button ID="btnRegresar" runat="server" Text="Atrás" CssClass="btn btn-outline-secondary" OnClick="btnRegresar_Click"  />
                                    <asp:Button ID="btnGenerarAfiliacion" runat="server" Text="Generar Afiliación Digital" CssClass="btn btn-success px-4" OnClick="btnGenerarAfiliacion_Click" />
                                    
                                </div>
                            </div>
                        </asp:Panel>
                        <asp:Panel ID="pnlPDF" runat="server" Visible="false">
                            <!-- Contenido principal -->
                            <div class="main-content">
                          <!-- Encabezado del visor -->
                          <div class="viewer-header">
                            <div>
                              <small class="text-muted">Previsualización documento a firmar</small><br />
                              <strong>Revise por favor antes de continuar</strong>
                            </div>
                            <div>
                              <asp:Button ID="btnRegresarPdf" runat="server" Text="Regresar" CssClass="btn btn-outline-secondary me-2" OnClick="btnRegresarPdf_Click" />
                              <asp:Button ID="btnContinuarFirma" runat="server" Text="Solicitar Firma Digital " CssClass="btn btn-primary" OnClick="btnContinuarFirma_Click" />
                            </div>
                          </div>
                          <!-- Cuerpo con PDF embebido -->
                          <div class="viewer-body">
                            <asp:Literal ID="ltPdfViewer" runat="server" />
                          </div>
                        </div>
                       </asp:Panel> 
                        <asp:Panel ID="pnlEnvioCorreo" runat="server" Visible="false">
                            
                            <%--<div class="container d-flex justify-content-center align-items-center" style="min-height: 60vh;">
                                <div class="text-center bg-white p-5 rounded shadow" style="max-width: 620px; width:100%;">
                                <!-- Ícono de documento con borde verde (Bootstrap Icons) -->
                                <div class="mb-3">
                                    <span class="d-inline-flex align-items-center justify-content-center rounded-circle" style="width:80px; height:80px; background:#eaf8ee; border:3px solid #4e89f2;">
                                        <i class="bi bi-envelope-paper" style="font-size: 2.5rem; color:#4e89f2;"></i>
                                    </span>
                                </div>
                                <h3 class="fw-bold mb-2">¡Envío de correo!</h3>
                                <p class="mb-4">
                                    ¡Para completar el diligenciamiento del formulario, se solicitaran firmas!<br />
                                    Por favor, pulsa el siguiente botón para enviar correo y completar el proceso de Afiliación.
                                </p>
                                <asp:Button ID="btnEnvioCorreo" runat="server" Text="Envíar correo electrónico" CssClass="btn btn-primary px-4" OnClick="btnEnvioCorreo_Click" />
                                <asp:Button ID="btnRegresarCorreo" runat="server" Text="Atrás" CssClass="btn btn-outline-secondary me-2" />
                            </div>
                            </div>--%>
                            <uc9:ctrfirma ID="ctrfirma1" runat="server" />
                        </asp:Panel>
                    </asp:View>
                </asp:MultiView>
            </div>
           
        </div>
    </div>

    
</asp:Content>

