<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ctrTramite.ascx.cs" Inherits="controls_AFE_ctrTramite" %>

<asp:Button ID="btnGenerarAE" runat="server" Text="Generar AE" OnClick="btnGenerarAE_Click" Visible="false" />    
<div class="row">
    <div class="col-md-4 col-lg-4">
        <div class="form-group">
            <label class="control-label">Tipo Trámite</label>
            <asp:DropDownList ID="drpTipoTramite" runat="server" CssClass="form-control" Enabled="false">
                <asp:ListItem Text="Afiliación" Value="1" Selected="True"></asp:ListItem>
                <asp:ListItem Text="Novedad" Value="2"></asp:ListItem>                            
            </asp:DropDownList>
        </div>
    </div>
    <div class="col-md-4 col-lg-4">
        <div class="form-group">
            <label class="control-label">Tipo Afiliacion</label>
            <asp:DropDownList ID="drpTipoAfiliacion" runat="server" CssClass="form-control" Enabled="false">
                <asp:ListItem Text="Cotizante o Cabeza de Familia" Value="1"></asp:ListItem>
                <asp:ListItem Text="Beneficiario o afiliado adicional" Value="2"></asp:ListItem>
                <asp:ListItem Text="Colectiva" Value="3"></asp:ListItem>
                <asp:ListItem Text="Institucional" Value="4"></asp:ListItem>
                <asp:ListItem Text="De Oficio" Value="5"></asp:ListItem>
                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
            </asp:DropDownList>                        
        </div>
    </div>
    <div class="col-md-4 col-lg-4">
        <div class="form-group">
            <label class="control-label">Régimen</label>
            <asp:DropDownList ID="drpRegimen" runat="server" CssClass="form-control" Enabled="false">
                <asp:ListItem Text="Subsidiado" Value="1"></asp:ListItem>
                <asp:ListItem Text="Contributivo" Value="2"></asp:ListItem>
                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" CssClass="text-red" InitialValue="-1" ValidationGroup="Registro"
                ErrorMessage="Régimen vacio" ControlToValidate="drpRegimen"></asp:RequiredFieldValidator>
        </div>
    </div>
                        
</div>
<div class="row">
    <div class="col-md-4 col-lg-4">
        <div class="form-group">
            <label class="control-label">Contribución solidaria</label>
            <asp:DropDownList ID="drpContribucion" runat="server" CssClass="form-control" Enabled="false">
                <asp:ListItem Text="Si" Value="1"></asp:ListItem>
                <asp:ListItem Text="No" Value="2"></asp:ListItem>                           
                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-red" InitialValue="-1" ValidationGroup="Registro"
                ErrorMessage="Contribución solidaria vacia" ControlToValidate="drpContribucion"></asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="col-md-4 col-lg-4">
        <div class="form-group">
            <label class="control-label">Tipo afiliado</label>
            <asp:DropDownList ID="drpTipoAfiliado" runat="server" CssClass="form-control" Enabled="false">
                <asp:ListItem Text="Cotizante" Value="1"></asp:ListItem>
                <asp:ListItem Text="Cabeza de familia" Value="2"></asp:ListItem>
                <asp:ListItem Text="Beneficiario" Value="3"></asp:ListItem>
                <asp:ListItem Text="Afiliado adicional" Value="4"></asp:ListItem>
                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" CssClass="text-red" InitialValue="-1" ValidationGroup="Registro"
                ErrorMessage="Tipo afiliado vacio" ControlToValidate="drpTipoAfiliado"></asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="col-md-4 col-lg-4">
        <div class="form-group">
            <label class="control-label">Tipo Cotizante</label>
            <asp:DropDownList ID="drpTipoCotizante" runat="server" CssClass="form-control" Enabled="false">
                <asp:ListItem Text="Independiente" Value="1"></asp:ListItem>
                <asp:ListItem Text="Pensionado" Value="2"></asp:ListItem>
                <asp:ListItem Text="Dependiente" Value="3"></asp:ListItem>
                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
            </asp:DropDownList>                        
        </div>
    </div>
</div>
