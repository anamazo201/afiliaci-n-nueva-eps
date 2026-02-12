<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ctrContacto.ascx.cs" Inherits="controls_AFE_ctrContacto" %>
<%@ Register Src="ctrDireccion.ascx" TagName="ctrDireccion" TagPrefix="uc1" %>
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

<style>
    .info-box1 {
        display: flex;
        justify-content: space-between;
        align-items: center;
        padding: 1rem;
        border: 1px solid #517FF5;
        background:#007bff;
        border-radius: .5rem;
        color:#fff;
        font-size:1.1rem;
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

<div class="row">
    <div class="col-md-4 col-lg-4">
        <label class="control-label">Etnia
             <span class="text-danger text-xs"> *</span>
        </label>
        <asp:DropDownList ID="drpEtniaCot" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpEtniaCot_SelectedIndexChanged">
            <asp:ListItem Text="1.Indígena" Value="1"></asp:ListItem>
            <asp:ListItem Text="2.Rrom (gitano)" Value="2"></asp:ListItem>
            <asp:ListItem Text="3.Raizal (San Andrés y Providencia y Santa Catalina)" Value="3"></asp:ListItem>
            <asp:ListItem Text="4.Palenquero (San Basilio de Palenque)" Value="4"></asp:ListItem>
            <asp:ListItem Text="5.Población Negra, Afrodescendientes" Value="5"></asp:ListItem>
            <asp:ListItem Text="6.Ninguna" Value="6"></asp:ListItem>
            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
        </asp:DropDownList>
        <asp:RequiredFieldValidator ID="rfvEtnia" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios" InitialValue="-1"
            ErrorMessage="Seleccionar Etnia" SetFocusOnError="true" ControlToValidate="drpEtniaCot"></asp:RequiredFieldValidator>
    </div>
    <div class="col-md-3 col-lg-3">
        <label class="control-label">Comu. Indigena</label>
        <asp:TextBox ID="txtComunidadIndigena" runat="server" CssClass="form-control text-uppercase" onKeyPress="return SoloTexto();" AutoComplete="off" onpaste="return false;" oncopy="return false;" Enabled="false"></asp:TextBox>
        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="Registro"
            ErrorMessage="Comunidad Indig. vacia" SetFocusOnError="true" ControlToValidate="txtComunidadIndigena"></asp:RequiredFieldValidator>--%>
    </div>
    <div class="col-md-2 col-lg-2">
        <div class="form-group">
            <label class="control-label">Discapacidad
                <span class="text-danger text-xs"> *</span>
            </label>
            <asp:DropDownList ID="drpDiscapacidad" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpDiscapacidad_SelectedIndexChanged">
                <asp:ListItem Text="Si" Value="1"></asp:ListItem>
                <asp:ListItem Text="No" Value="2"></asp:ListItem>
                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="rfvDiscapacidad" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios" InitialValue="-1"
                ErrorMessage="Seleccionar Discapacidad" SetFocusOnError="true" ControlToValidate="drpDiscapacidad"></asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="col-md-3 col-lg-3" runat="server">
        <div class="form-group">
            <label class="control-label labelNew">Categoría</label>
            <asp:DropDownList ID="drpCategoriaCot" runat="server" CssClass="form-control" Enabled="false">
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
<div class="row pt-2">
    <div class="col-md-3 col-lg-3">
        <div class="form-group">
            <label class="control-label">Teléfono Fijo 
                <%--<asp:Literal ID="litTelefono" runat="server" Text="<span class='text-danger d-none'>*</span>"></asp:Literal>--%>
            </label>
            <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" AutoComplete="off" MaxLength="10" onkeypress="ValorNum();"></asp:TextBox>
            <%--<asp:RequiredFieldValidator ID="rfvTelefono" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios"
                ErrorMessage="Teléfono vacio" SetFocusOnError="true" ControlToValidate="txtTelefono"></asp:RequiredFieldValidator>--%>
        </div>
    </div>
    <div class="col-md-3 col-lg-3">
        <div class="form-group">
            <label class="control-label">Celular 
               <%-- <span class="text-danger text-xs"> *</span>--%>
            </label>
            <asp:TextBox ID="txtCelular" runat="server" CssClass="form-control" AutoComplete="off" MaxLength="10" onkeypress="ValorNum();"></asp:TextBox>
            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios"
                ErrorMessage="Celular vacio" SetFocusOnError="true" ControlToValidate="txtCelular"></asp:RequiredFieldValidator>--%>
        </div>
    </div>
    <div class="col-md-4 col-lg-4">
        <label class="control-label">Correo 
             <span class="text-danger text-xs"> *</span>
        </label>
        <div class="input-group">
            <div class="input-group-prepend">
                <span class="input-group-text">
                    <i class="far fa-envelope fa-fw"></i>
                </span>
            </div>
            <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" AutoComplete="off" placeholder="name@correo.com"></asp:TextBox>
        </div>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios"
                ErrorMessage="Correo vacio" ControlToValidate="txtCorreo" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ToolTip="Formato correo invalido"
            ControlToValidate="txtCorreo" Display="Dynamic" ErrorMessage="Formato invalido"
            SetFocusOnError="True" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios"
            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"> </asp:RegularExpressionValidator>
    </div>
</div>
<div class="row">
    <div class="col-md-2 col-lg-2">
        <div class="form-group">
            <label class="control-label">Encuesta Sisbén
                 <asp:Literal ID="LitEncuestaSisben" runat="server" Text="<span class='text-danger d-none'>*</span>"></asp:Literal>
            </label>
            <asp:DropDownList ID="drpTieneEncuestaSisben" runat="server" AutoPostBack="true" 
                    CssClass="form-control" OnSelectedIndexChanged="drpTieneEncuestaSisben_SelectedIndexChanged">
                <asp:ListItem Text="1.Si" Value="1"></asp:ListItem>
                <asp:ListItem Text="2.No" Value="2"></asp:ListItem>
                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="rfvEncuestaSisben" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios" InitialValue="-1"
                ErrorMessage="Seleccionar encuesta" SetFocusOnError="true" ControlToValidate="drpTieneEncuestaSisben"></asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="col-md-3 col-lg-3">
        <div class="form-group">
            <label class="control-label ">Clasif. Sisbén
                <asp:Literal ID="LitClasfSisben" runat="server" Text="<span class='text-danger d-none'>*</span>"></asp:Literal>
            </label>
            <asp:DropDownList ID="drpClasificacionSisben" runat="server" CssClass="form-control" Enabled="false" OnSelectedIndexChanged="drpClasificacionSisben_SelectedIndexChanged" AutoPostBack="true">
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="rfvClasfSisben" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios" InitialValue="-1"
                ErrorMessage="Clasf.Sisben vacio" SetFocusOnError="true" ControlToValidate="drpClasificacionSisben"></asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="col-md-7 col-lg-7">
        <div class="form-group">
            <label class="control-label">Grupo Población Especial</label>
            <asp:DropDownList ID="drpPoblacionEsp" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpPoblacionEsp_SelectedIndexChanged" AutoPostBack="true">
            </asp:DropDownList>
        </div>
    </div>
</div>
<div class="row" id="rwDatosCotizante" runat="server" visible="false">
    <div class="col-md-4 col-lg-4">
        <div class="form-group">
            <label class="control-label ">ARL
                <asp:Literal ID="litARL" runat="server" Text="<span class='text-danger d-none'>*</span>"></asp:Literal>
            </label>
            <asp:DropDownList ID="drpArl" runat="server" CssClass="form-control">
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="rfvArl" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios" InitialValue="-1"
                ErrorMessage="Arl vacio" SetFocusOnError="true" ControlToValidate="drpArl"></asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="col-md-4 col-lg-4">
        <div class="form-group">
            <label class="control-label">AFP
                <asp:Literal ID="litAFP" runat="server" Text="<span class='text-danger d-none'>*</span>"></asp:Literal>
            </label>
            <asp:DropDownList ID="drpAfp" runat="server" CssClass="form-control">
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="rfvAfp" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios" InitialValue="-1"
                ErrorMessage="Afp vacio" SetFocusOnError="true" ControlToValidate="drpAfp"></asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="col-md-2 col-lg-2">
        <div class="form-group">
            <label class="control-label labelNew">IBC
                <asp:Literal ID="litSalario" runat="server" Text="<span class='text-danger d-none'>*</span>"></asp:Literal>
            </label>
            <div class="input-group">
                <div class="input-group-prepend">
                    <span class="input-group-text">$</span>
                </div>
                <asp:TextBox ID="txtSalario" runat="server" CssClass="form-control" AutoComplete="off" onpaste="return false;" oncopy="return false;" onkeyup="format1(this)" onkeypress="ValorNum();" onchange="format1(this)"></asp:TextBox>                
            </div>
            <asp:RequiredFieldValidator ID="rfvSalario" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios"
                    ErrorMessage="IBC vacio" SetFocusOnError="true" ControlToValidate="txtSalario"></asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="col-md-2 col-lg-2">
        <div class="form-group">
            <label class="control-label ">Tarifa Contrib.
                 <asp:Literal ID="litTarifa" runat="server" Text="<span class='text-danger d-none'>*</span>"></asp:Literal>
            </label>
            <asp:TextBox ID="txtTarifaContribucion" runat="server" CssClass="form-control" AutoComplete="off" onkeyup="format1(this)" onkeypress="ValorNum();" onchange="format1(this)" onpaste="return false;" oncopy="return false;"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvTarifa" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios"
                    ErrorMessage="Tarifa vacia" SetFocusOnError="true" ControlToValidate="txtTarifaContribucion"></asp:RequiredFieldValidator>
        </div>
    </div>
</div>
<uc1:ctrDireccion ID="ctrDireccion1" runat="server" />

<div class="row">
    <div class="col-md-4 col-lg-4">
        <div class="form-group">
            <label class="control-label">Departamento de residencia
                <span class="text-danger text-xs"> *</span>
            </label>
            <asp:DropDownList ID="drpDptoContacto" runat="server" AutoPostBack="true"
                CssClass="form-control" OnSelectedIndexChanged="drpDptoContacto_SelectedIndexChanged">
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios"
                ErrorMessage="Seleccionar departamento" SetFocusOnError="true" ControlToValidate="drpDptoContacto"></asp:RequiredFieldValidator>
        </div>
    </div>

    <div class="col-md-4 col-lg-4">
        <div class="form-group">
            <label class="control-label">Municipio de residencia
                <span class="text-danger text-xs"> *</span>
            </label>
            <asp:DropDownList ID="drpCiudadContacto" runat="server" AutoPostBack="true"
                CssClass="form-control" OnSelectedIndexChanged="drpCiudadContacto_SelectedIndexChanged">
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios"
                ErrorMessage="Seleccionar municipio" SetFocusOnError="true" ControlToValidate="drpCiudadContacto"></asp:RequiredFieldValidator>
        </div>
    </div>
    <div class="col-md-4 col-lg-4">
        <div class="form-group">
            <label class="control-label">Zona 
                <span class="text-danger text-xs"> *</span>
            </label>
            <asp:DropDownList ID="drpZona" runat="server" CssClass="form-control">
                <asp:ListItem Text="1.Cabecera Municipal" Value="1"></asp:ListItem>
                <asp:ListItem Text="2.Centro Poblado" Value="2"></asp:ListItem>
                <asp:ListItem Text="3.Rural Disperso" Value="3"></asp:ListItem>
                <asp:ListItem Text="4.Resto Rural" Value="4"></asp:ListItem>
                <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios"
                ErrorMessage="Seleccione la zona" SetFocusOnError="true" ControlToValidate="drpZona"></asp:RequiredFieldValidator>
        </div>
    </div>
</div>
<div class="row">
    <div class="col-md-3 col-lg-3">
        <div class="form-group">
            <label class="control-label">Localidad/Comuna 
                <asp:Literal ID="litLocalidad" runat="server" Text="<span class='text-danger d-none'>*</span>"></asp:Literal>
            </label>
            <asp:TextBox ID="txtLocalidad" runat="server" CssClass="form-control" AutoComplete="off" onpaste="return false;" oncopy="return false;" MaxLength="12"></asp:TextBox>
           <%-- <asp:RequiredFieldValidator ID="rfvLocalidad" runat="server" Display="Dynamic" CssClass="text-danger text-md" ValidationGroup="Datoscomplementarios"
                    ErrorMessage="Localidad vacia" SetFocusOnError="true" ControlToValidate="txtLocalidad"></asp:RequiredFieldValidator>--%>
        </div>
    </div>
    <div class="col-md-9 col-lg-9">
        <div class="form-group">
            <label class="control-label">IPS
                <span class="text-danger text-xs"> *</span>
            </label>
            <asp:DropDownList ID="drpIps" runat="server" CssClass="form-control">
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" Display="Dynamic" CssClass="text-danger text-md" InitialValue="-1"
                ErrorMessage="Ips vacio" SetFocusOnError="true" ControlToValidate="drpIps" ValidationGroup="Datoscomplementarios"></asp:RequiredFieldValidator>
        </div>
    </div>
</div>

<div class="row" id="rwAgregarBeneficiario" runat="server" visible="false">
    <div class="col-md-12 col-lg-12">
        <fieldset class="info-box1">           
              <b>¿Desea agregar Beneficiarios a la Afiliación?</b>           
            <div class="options">
                <asp:RadioButtonList ID="rblAgregarBeneficiario" runat="server"
                    RepeatDirection="Horizontal" RepeatLayout="Flow"
                    CssClass="replicar-list">
                    <asp:ListItem Text="SI" Value="Si" />
                    <asp:ListItem Text="NO" Value="No"/>
                </asp:RadioButtonList>
            </div>
        </fieldset>
    </div>
</div>
