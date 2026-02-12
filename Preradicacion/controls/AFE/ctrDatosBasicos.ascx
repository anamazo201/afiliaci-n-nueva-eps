<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ctrDatosBasicos.ascx.cs" Inherits="controls_AFE_ctrDatosBasicos" %>

<div class="row">
    <div class="col-md-3 col-lg-3">
        <div class="form-group">
            <label class="control-label">Tipo Documento</label>
            <asp:DropDownList ID="drpTipoDocumentoCot" runat="server" CssClass="form-control" Enabled="false">
            </asp:DropDownList>
            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" CssClass="text-red" InitialValue="-1" ValidationGroup="Registro"
                ErrorMessage="Tipo documento vacio" ControlToValidate="drpTipoDocumentoCot"></asp:RequiredFieldValidator>--%>
        </div>
    </div>
    <div class="col-md-3 col-lg-3">
        <div class="form-group">
            <label class="control-label">No.Documento</label>
            <asp:TextBox ID="txtNoDocumentoCot" runat="server" Enabled="false" CssClass="form-control text-uppercase" onkeypress="ValorNum();" AutoComplete="off" onpaste="return false;" oncopy="return false;"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-2 col-lg-2">
            <div class="form-group">
            <label class="control-label">P. Apellido 
                <span class="text-danger text-xs"> *</span>
            </label>
            <asp:TextBox ID="txtPApellido" runat="server" CssClass="form-control text-uppercase" onkeypress="SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" CssClass="text-danger" ValidationGroup="CabezaGrupoFamiliar"
                ErrorMessage="P.Apellido vacio" SetFocusOnError="true" ControlToValidate="txtPApellido"></asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="col-md-2 col-lg-2">
            <div class="form-group">
            <label class="control-label">S. Apellido </label>
            <asp:TextBox ID="txtSApellido" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;"></asp:TextBox>                    
        </div>
    </div>
    <div class="col-md-2 col-lg-2">
        <div class="form-group">
            <label class="control-label labelNew">P. Nombre 
                <span class="text-danger text-xs"> *</span>
            </label>
            <asp:TextBox ID="txtPNombre" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" CssClass="text-danger" ValidationGroup="CabezaGrupoFamiliar"
                ErrorMessage="P.Nombre vacio" SetFocusOnError="true" ControlToValidate="txtPNombre"></asp:RequiredFieldValidator>
        </div>
    </div>      
</div>
<div class="row">
            
    <div class="col-md-2 col-lg-2">
        <div class="form-group">
            <label class="control-label">S. Nombre </label>
            <asp:TextBox ID="txtSNombre" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;"></asp:TextBox>                   
        </div>
    </div>
    <div class="col-md-2 col-lg-2">
        <div class="form-group">
            <label class="control-label">Sexo Biológico
                <span class="text-danger text-xs"> *</span>
            </label>
            <asp:DropDownList ID="drpSexo" runat="server" CssClass="form-control">
                <asp:ListItem Text="1.F" Value="1"></asp:ListItem>
                <asp:ListItem Text="2.M" Value="2"></asp:ListItem>
                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-danger" ValidationGroup="CabezaGrupoFamiliar"
                ErrorMessage="Sexo biológico vacio" SetFocusOnError="true" ControlToValidate="drpSexo"></asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="col-md-2 col-lg-2">
        <div class="form-group">
            <label class="control-label">Sexo Ident.
                <span class="text-danger text-xs"> *</span>
            </label>
            <asp:DropDownList ID="drpSexoIdenti" runat="server" CssClass="form-control" >
                <asp:ListItem Text="1.Femenino" Value="1"></asp:ListItem>
                <asp:ListItem Text="2.Masculino" Value="2"></asp:ListItem>                       
                <asp:ListItem Text="3.Transgenero" Value="3"></asp:ListItem>
                <asp:ListItem Text="4.No Binario" Value="4"></asp:ListItem>
                <asp:ListItem Text="5.Otro" Value="5"></asp:ListItem>
                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-danger" ValidationGroup="CabezaGrupoFamiliar"
                ErrorMessage="Sexo identificación vacio" SetFocusOnError="true" ControlToValidate="drpSexoIdenti"></asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="col-md-3 col-lg-3">
        <label class="control-label">País
            <span class="text-danger text-xs"> *</span>
        </label>
        <asp:DropDownList ID="drpPais" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpPais_SelectedIndexChanged">
        </asp:DropDownList>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-danger" ValidationGroup="CabezaGrupoFamiliar"
                ErrorMessage="Pais vacio" SetFocusOnError="true" ControlToValidate="drpPais"></asp:RequiredFieldValidator>
    </div>
    <div class="col-md-3 col-lg-3">
        <div class="form-group">
            <label class="control-label">Nacionalidad
                <span class="text-danger text-xs"> *</span>
            </label>
            <asp:DropDownList ID="drpNacionalidadCot" runat="server" CssClass="form-control">                                            
            </asp:DropDownList> 
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-danger" ValidationGroup="CabezaGrupoFamiliar"
                ErrorMessage="Nacionalidad vacia" SetFocusOnError="true" ControlToValidate="drpNacionalidadCot"></asp:RequiredFieldValidator>
        </div>
    </div>
    
</div>
<div class="row">
    <div class="col-md-4 col-lg-4">
        <div class="form-group">
            <label class="control-label">Departamento (Lugar de nacimiento)
                <span class="text-danger text-xs"> *</span>
            </label>
            <asp:DropDownList ID="drpDepartamentoLugar" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpDepartamentoLugar_SelectedIndexChanged">
            </asp:DropDownList>
           <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-danger" ValidationGroup="CabezaGrupoFamiliar"
                ErrorMessage="Departamento vacio" SetFocusOnError="true" ControlToValidate="drpDepartamentoLugar"></asp:RequiredFieldValidator>--%>
        </div>
    </div>
    <div class="col-md-4 col-lg-4">
        <div class="form-group">
            <label class="control-label">Municipio (Lugar de nacimiento)</label>
            <asp:DropDownList ID="drpMunicipioLugar" runat="server" CssClass="form-control">
            </asp:DropDownList>                    
        </div>
    </div>
    <div class="col-md-3 col-lg-3">
        <div class="form-group">
            <label class="control-label">Fecha Nacimiento </label>
            <div class="input-group">
                <div class="input-group-prepend">
                    <span class="input-group-text">
                        <i class="far fa-calendar-alt"></i>
                    </span>
                </div>
                <asp:TextBox ID="txtFNacimiento" runat="server" CssClass="form-control" Enabled="false" MaxLength="10" placeholder="dd/mm/aaaa" AutoComplete="Off" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>                                        
            </div>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="CabezaGrupoFamiliar"
                    ErrorMessage="Fecha vacia" SetFocusOnError="true" ControlToValidate="txtFNacimiento"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="txtFNacimiento" ToolTip="Fecha Incorrecta" ValidationGroup="CabezaGrupoFamiliar"
                    Display="Dynamic" EnableClientScript="true" runat="server" ErrorMessage="Fecha Incorrecta"
                    ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                    SetFocusOnError="true" CssClass="text-red text-xs"> </asp:RegularExpressionValidator>
        </div>
    </div>
</div>