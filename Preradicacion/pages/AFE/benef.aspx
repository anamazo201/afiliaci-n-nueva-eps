<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="benef.aspx.cs" Inherits="master_Default" %>

<%@ Register Src="../../controls/AFE/ctrFileUploadDocumentos.ascx" TagName="ctrFileUploadDocumentos" TagPrefix="uc1" %>

<%@ Register src="../../controls/AFE/ctrGrupoFamiliar.ascx" tagname="ctrGrupoFamiliar" tagprefix="uc3" %>

<%@ Register src="../../controls/Message.ascx" tagname="Message" tagprefix="uc2" %>
<%@ Register src="../../controls/MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc4" %>

<%--<%@ Register src="../../controls/AFE/ctrTitle.ascx" tagname="ctrTitle" tagprefix="uc5" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script src="https://code.jquery.com/jquery-3.5.1.min.js"></script>
    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.bundle.min.js"></script>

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


    <%--Mostrar el loading de espera--%>
    <script type="text/javascript">
        function mostrarLoading() {
            document.getElementById("loadingPanel").style.display = "block";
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<div class="pt-1"></div>
    <div class="callout callout-info">
        <h4 class="text-bold text-info">SISTEMA DIGITAL DE AFILIACIÓN Y NOVEDAD ELECTRÓNICA</h4>
        <p>Sistema que permite registrar tus solicitudes de afiliaciones de manera rápida y segura. </p>  
    </div>--%>
   <%-- <uc5:ctrTitle ID="ctrTitle1" runat="server" />--%>
    <uc2:Message ID="Message1" runat="server" />
    <uc4:MessageAlert ID="MessageAlert1" runat="server" />
    <div class="d-flex justify-content-center">
        <asp:Panel ID="pnlTieneBenf" runat="server" Visible="false">
            <div class="card card-primary" style="width: 90%">
                <div class="card-header">
                    <h3 class="card-title text-bold">Información de Beneficiarios </h3>
                </div>
                <div class="card-body">
                    <h4>¿Desea agregar Beneficiarios a la Afiliación?</h4>
                </div>
                <div class="card-footer">
                    <asp:Button ID="btnSi" runat="server" Text="Si"
                        CssClass="btn btn-dark" OnClick="btnSi_Click" />
                    <asp:Button ID="btnNo" runat="server" Text="No"
                        CssClass="btn btn-default" OnClick="btnNo_Click" />
                </div>
            </div>
            
        </asp:Panel>
    </div>

    <asp:Panel ID="pnlDatosBeneficiarios" runat="server" Visible="false">
        <div class="d-flex justify-content-center">
            <div class="row">
                <div class="card card-blue" style="width: 550px;" id="rwDatosBef" runat="server">
                    <div class="card-header">
                        <h3 class="card-title text-bold">INGRESAR DATOS DEL BENEFICIARIO </h3>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="col-md-8 col-lg-8">
                                <div class="form-group">
                                    <label class="control-label">Tipo Documento</label>
                                    <asp:DropDownList ID="drpTipoDocumentoBenf" runat="server" CssClass="form-control ddlTipoDoc" onchange="onChangeTipoDocumento(this)">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" CssClass="text-red" InitialValue="-1" ValidationGroup="continuar"
                                        ErrorMessage="Tipo documento vacio" ControlToValidate="drpTipoDocumentoBenf"></asp:RequiredFieldValidator>
                                </div>
                            </div>

                            <div class="col-md-4 col-lg-4">
                                <label class="control-label">No.Documento</label>
                                <asp:TextBox ID="txtNoDocumento" runat="server" CssClass="form-control" AutoComplete="off" onkeypress="return validarNoDocumento(event, this)"
                                            oninput="limpiarNoDocumento(this)"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" CssClass="text-red" ValidationGroup="continuar"
                                    ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumento"></asp:RequiredFieldValidator>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-md-6 col-lg-6">
                                <label class="control-label">Fecha Nacimiento </label>
                                <div class="input-group">
                                    <div class="input-group-prepend">
                                        <span class="input-group-text">
                                            <i class="far fa-calendar-alt"></i>
                                        </span>
                                    </div>
                                    <asp:TextBox ID="txtFNacimiento" runat="server" CssClass="form-control" placeholder="dd/mm/aaaa" MaxLength="10" AutoComplete="Off" onkeyup="mascara(this,'/',patron,true)" AutoPostBack="true" OnTextChanged="txtFNacimiento_TextChanged"></asp:TextBox>
                                </div>                                
                            </div>
                            <div class="col-md-6 col-lg-6">
                                <div class="form-group">
                                    <label class="control-label">Parentesco</label>
                                    <asp:DropDownList ID="drpParentesco" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpParentesco_SelectedIndexChanged">
                                    </asp:DropDownList>                                    
                                </div>
                            </div>

                        </div>
                        <div class="row" id="rwUpc" runat="server" visible="false">
                            <div class="col-md-6 col-lg-6">
                                <div class="form-group">
                                    <label class="control-label">¿Aplica para UPC adicional?</label>
                                    <asp:DropDownList ID="drpUPC" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpUPC_SelectedIndexChanged" >
                                        <asp:ListItem Text="Si" Value="Si"></asp:ListItem> 
                                        <asp:ListItem Text="No" Value="No"></asp:ListItem> 
                                        <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem> 
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-4 col-lg-4" id="rwUpcValor" runat="server" visible="false">
                                <div class="form-group">
                                     <label class="control-label">Valor UPC</label>
                                    <div class="input-group">
                                        <div class="input-group-prepend">
                                            <span class="input-group-text">$</span>
                                        </div>
                                        <asp:TextBox ID="txtValorUpc" runat="server" CssClass="form-control" AutoComplete="off" onpaste="return false;" oncopy="return false;" onkeyup="format1(this)" onkeypress="ValorNum();" onchange="format1(this)"></asp:TextBox>                
                                    </div>                                    
                                </div>
                            </div>
                            <%--Categoria discapacidad para Upc--%>
                            <div class="col-md-5 col-lg-5" id="rwCategoriaDiscapacidad" runat="server" visible="false">
                               <div class="form-group">
                                    <label class="control-label">Categoría discapacidad</label>
                                    <asp:DropDownList ID="drpCategoriaDiscapacidad" runat="server" CssClass="form-control" >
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
                                </div>
                            </div>
                        </div>
                        <div class="row">                            
                            <uc1:ctrFileUploadDocumentos ID="ctrFileUploadDocumentos1" runat="server" />
                        </div>
                        <div class="row">
                            <asp:Literal ID="litErrorArchivo" runat="server" />
                        </div>
                    </div>
                    <div class="card-footer">
                        <asp:Button ID="btnValidarBeneficiario" runat="server" Text="VALIDAR BENEFICIARIO" class="btn btn-success btn-block" OnClick="btnValidarBeneficiario_Click" OnClientClick="mostrarLoading();" />
                    </div>
                </div>
            </div>

        </div>
    </asp:Panel>
    <div class="col-md-12 col-lg-12">                       
        <uc3:ctrGrupoFamiliar ID="ctrGrupoFamiliar1" runat="server" />
               
    </div>
  
    <div class="col-md-12 col-lg-12"> 
        <div class="text-right p-2" style="margin-bottom: 30px">
            <asp:Button ID="btnAtras" runat="server" Text="Atras" class="btn btn-dark" OnClick="btnAtras_Click" />
            <asp:Button ID="btnNuevoBeneficiario" runat="server" CausesValidation="false" Text="Adicionar Nuevo Beneficiario" class="btn btn-primary" Visible="false" OnClick="btnNuevoBeneficiario_Click" />
            <asp:Button ID="btnContinuar" runat="server" Text="Continuar" class="btn btn-success" OnClick="btnContinuar_Click" />
        </div>
    </div>
    <div id="loadingPanel" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background-color: rgba(232,232,232,0.6); z-index: 9999;">
        <div style="position: absolute; top: 40%; left: 50%; transform: translate(-50%, -50%);">
            <div style="background-color: #fff; border: 1px solid #ccc; padding: 30px 40px; border-radius: 8px; box-shadow: 0 0 15px rgba(0,0,0,0.2); text-align: center;">
                <div class="spinner-border text-primary" style="width: 3rem; height: 3rem;" role="status"></div>
                <p style="margin-top: 15px; font-size: 18px; font-weight: bold; color: #333;">Validando Extracción de Datos...</p>
            </div>
        </div>
    </div>
</asp:Content>

