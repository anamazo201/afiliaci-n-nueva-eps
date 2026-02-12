<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WizardCopia.aspx.cs" Inherits="Wizard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Formulario Wizard</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="dist/css/adminlte.min.css" rel="stylesheet" />
    <style>
        .wizard-step {
            padding: 10px;
            margin-bottom: 5px;
            font-weight: bold;
            color: white;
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
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="w-100 bg-dark text-white py-3 shadow-sm d-flex">            
            <img src="dist/img/logo1-removebg.png" alt="Logo" style="height: 50px;"class="ml-4 mr-4"  />           
            <h4 class="font-weight-bold">FORMULARIO ÚNICO DE AFILIACIÓN Y REGISTRO NOVEDADES AL SGSSS</h4>
        </div>

        <div class="mt-4">
            <div class="row col-md-12">
                <!-- Lado izquierdo: pasos -->
                <div class="col-md-3">                  

                    <div id="step1" class="wizard-step step-active d-flex justify-content-between align-items-center">1. Actualización datos complementarios 
                        <span class="badge badge-primary " id="badge1" runat="server"></span></div>
                    <div id="step2" class="wizard-step step-inactive d-flex justify-content-between align-items-center">2. Selección de EPS e IPS 
                        <span class="badge badge-primary" id="badge2" runat="server">0%</span></div>
                    <div id="step3" class="wizard-step step-inactive d-flex justify-content-between align-items-center">3. Declaraciones y autorizaciones 
                        <span class="badge badge-primary" id="badge3" runat="server">0%</span></div>
                    <div id="step4" class="wizard-step step-inactive d-flex justify-content-between align-items-center">4. Resumen de novedad 
                        <span class="badge badge-primary" id="badge4" runat="server">0%</span></div>
                </div>

                <!-- Centro: contenido -->
                <div class="col-md-9 wizard-content">
                    <asp:MultiView ID="WizardView" runat="server" ActiveViewIndex="0">
                        <asp:View ID="View1" runat="server">
                            <div class="form-group">
                                <label>Tipo de documento</label>
                                <asp:DropDownList ID="ddlTipoDoc" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Seleccione..." Value="" />
                                    <asp:ListItem Text="Cédula" Value="CC" />
                                    <asp:ListItem Text="Tarjeta de Identidad" Value="TI" />
                                </asp:DropDownList>
                            </div>
                            <div class="form-group">
                                <label>No. de documento</label>
                                <asp:TextBox ID="txtDocumento" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <label>Tipo de afiliación</label>
                                <asp:DropDownList ID="ddlAfiliacion" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Seleccione..." Value="" />
                                    <asp:ListItem Text="Cotizante" Value="Cotizante" />
                                    <asp:ListItem Text="Beneficiario" Value="Beneficiario" />
                                </asp:DropDownList>
                            </div>
                            <div class="form-group">
                                <label>Archivo</label>
                                <asp:FileUpload ID="fileUpload" runat="server" CssClass="form-control" />
                            </div>
                            <asp:Button ID="btnNext1" runat="server" Text="Siguiente" CssClass="btn btn-success" OnClick="btnNext1_Click" />
                        </asp:View>

                        <asp:View ID="View2" runat="server">
                            <h5>¡Estás en el paso 2!</h5>

                            <div class="card card-danger card-outline">
                                <div class="card-header">
                                    <h3 class="card-title">
                                        <i class="fas fa-edit"></i>Digitar Folio Cartulina</h3>
                                    <div class="card-tools">
                                        <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                                            <i class="fas fa-minus"></i>
                                        </button>
                                    </div>
                                </div>
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-md-3 col-lg-3">
                                            <div class="form-group-sm">
                                                <label class="text-sm"> Proyecto
                                                    <br />
                                                </label>
                                                <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3 col-lg-3">
                                            <div class="form-group-sm">
                                                <label class="text-sm">Orip</label>
                                                <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-2 col-lg-2">
                                            <div class="form-group">
                                                <label class="text-sm">Matricula</label>
                                                <div class="input-group">
                                                    <asp:TextBox ID="txtNoMatricula" runat="server" CssClass="form-control" Autocomplete="off"
                                                        MaxLength="30"></asp:TextBox>
                                                    <span class="input-group-append">
                                                        <asp:Button ID="btnBuscar" runat="server" Text="..." ToolTip="Buscar" ValidationGroup="consulta"
                                                            CssClass="btn btn-dark" />
                                                    </span>
                                                </div>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic"
                                                    CssClass="text-red text-sm" ErrorMessage="Campo vacio" ControlToValidate="txtNoMatricula"
                                                    ValidationGroup="consulta"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-2 col-lg-2">
                                            <div class="form-group-sm">
                                                <label class="text-sm">Fecha Inicial </label>
                                                <asp:TextBox ID="txtFInicial" runat="server" CssClass="form-control" Autocomplete="off"
                                                    placeholder="yyyy-mm-dd" MaxLength="10" onkeyup="mascaraNew(this,'-',patron,true)"
                                                    onpaste="return false"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" Display="Dynamic"
                                                    CssClass="text-red" ErrorMessage="Campo vacio" ControlToValidate="txtFInicial"
                                                    ValidationGroup="grabar"></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ID="DateValidator" ControlToValidate="txtFInicial"
                                                    ValidationGroup="grabar" ToolTip="Formato Incorrecta" Display="Dynamic" EnableClientScript="true"
                                                    runat="server" ValidationExpression="^([1-3][0-9][0-9][0-9])-([0]?[1-9]|[1][0-2])-([0]?[1-9]|[1-2][0-9]|[3][0-1])$"
                                                    SetFocusOnError="true" CssClass="input-sm text-red"> Formato invalido </asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        
                                    </div>
            
           
                                </div>
                                <div class="card-footer">
                                    <asp:Button ID="btnBack1" runat="server" Text="Atrás" CssClass="btn btn-secondary" OnClick="btnBack1_Click" />
                                    <asp:Button ID="btnNext2" runat="server" Text="Siguiente" CssClass="btn btn-success" OnClick="btnNext2_Click" />
                                </div>
                            </div>
                        </asp:View>
                        
                        <asp:View ID="View3" runat="server">
                            <h5>¡Estás en el paso 3!</h5>
                            <asp:Button ID="btnBack2" runat="server" Text="Atrás" CssClass="btn btn-secondary" OnClick="btnBack2_Click" />
                            <asp:Button ID="btnNext3" runat="server" Text="Siguiente" CssClass="btn btn-success" OnClick="btnNext3_Click" />
                        </asp:View>

                        <asp:View ID="View4" runat="server">
                            <h5>Resumen de novedad</h5>
                            <asp:Button ID="btnBack3" runat="server" Text="Atrás" CssClass="btn btn-secondary" OnClick="btnBack3_Click" />
                            <asp:Button ID="btnFinish" runat="server" Text="Finalizar" CssClass="btn btn-primary" />
                        </asp:View>
                    </asp:MultiView>
                </div>
            </div>
        </div>
        
    </form>

    <script>
        function updateWizardSteps(stepIndex) {
            for (let i = 1; i <= 4; i++) {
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
        window.onload = function () {
            var stepIndex = <%= WizardView.ActiveViewIndex + 1 %>;
            updateWizardSteps(stepIndex);
        }
    </script>
</body>
</html>
