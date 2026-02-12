<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterCoordinador.master" AutoEventWireup="true" CodeFile="fileuser.aspx.cs" Inherits="master_Default" %>

<%@ Register Src="../../controls/Message.ascx" TagName="Message" TagPrefix="uc1" %>
<%@ Register Src="../../controls/MessageAlert.ascx" TagName="MessageAlert" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="content-header">
        <div class="container-fluid">
            <div class="row mb-3">
                <div class="col-sm-8">
                    <h1>Cargue masivo de usuarios</h1>
                </div>
            </div>
        </div>
        <!-- /.container-fluid -->
    </section>

    <uc1:Message ID="Message1" runat="server" />
    <uc2:MessageAlert ID="MessageAlert1" runat="server" />

    <div class="card card-secondary card-outline">
        <div class="card-header">
            <h3 class="card-title">
                <i class="fas fa-edit"></i>
                Seleccionar y Cargar Información</h3>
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
                        <label class="control-label">Rol</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpRol" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" CssClass="text-red text-xs" InitialValue="-1" ValidationGroup="Registro"
                            ErrorMessage="Tipo documento vacio" ControlToValidate="drpRol"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-4 col-lg-4">
                    <div class="form-group">
                        <label class="control-label">Cargo</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpCargo" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Cargo vacio" ControlToValidate="drpCargo"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label">Regimen</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpRegimen" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Subsidiado" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Contributivo" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Seleccionar Regimen" ControlToValidate="drpRegimen"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label">Regional</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpRegional" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Regional vacio" ControlToValidate="drpRegional"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <div class="form-group">
                            <label class="control-label">Zonal</label><span class="text-red">*</span>
                            <asp:DropDownList ID="drpZonal" runat="server" CssClass="form-control">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Zonal vacio" ControlToValidate="drpZonal"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12 col-lg-12">
                    <div class="form-group">
                        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" />
                        <h5>
                            <small class="Sub-heading">Las columnas del archivo deben estar separado por 
                            Tabulador - Extension permitida: (.csv)</small>
                        </h5>
                    </div>
                </div>
            </div>
            <div class="row table-bordered table-success">
                <div class="col-md-2 col-lg-2">
                    <div class="text-bold text-center">Codigo Asesor |</div>
                </div>
                <div class="col-md-2 col-lg-2">
                    <div class="text-bold text-center">No. Documento |</div>
                </div>
                <div class="col-md-2 col-lg-2">
                    <div class="text-bold text-center">Nombre usuario |</div>
                </div>
                <div class="col-md-2 col-lg-2">
                    <div class="text-bold text-center">Email |</div>
                </div>
                <div class="col-md-2 col-lg-2">
                    <div class="text-bold text-center">Oficina base |</div>
                </div>
            </div>
        </div>
        <div class="card-footer">
            <asp:Button ID="btnProcesar" runat="server" Text="Procesar Producción" OnClientClick="return confirm('¿Realmente desea Crear los usuarios?')" CssClass="btn btn-primary" OnClick="btnProcesar_Click" ValidationGroup="Registro" />
            <asp:Button ID="btnDescargar" runat="server" Text="Descargar Resultado" Visible="false" CssClass="btn btn-success" OnClick="btnDescargar_Click" />
        </div>
    </div>
</asp:Content>

