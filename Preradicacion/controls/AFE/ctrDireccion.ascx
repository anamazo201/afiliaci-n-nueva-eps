<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ctrDireccion.ascx.cs" Inherits="controls_AFE_ctrDireccion" %>

    <style>
        .direccion-output {
            border: 2px dashed #198754;
            background-color: #e9fbe9;
            color: #14532d;
            font-weight: 600;
            padding: 10px;
            border-radius: 6px;
        }
    </style>

<script>
        document.addEventListener("DOMContentLoaded", function () {
            const txtTextoNumero = document.getElementById('<%= txtTextoNumero.ClientID %>');
            const ddtUbicaciones = document.getElementById('<%= ddtUbicaciones.ClientID %>');
            const ddtCardinal1 = document.getElementById('<%= ddtCardinal1.ClientID %>');
            const txtTextoNumero2 = document.getElementById('<%= txtTextoNumero2.ClientID %>');
            const txtNumero1 = document.getElementById('<%= txtNumero1.ClientID %>');
            const ddtCardinal2 = document.getElementById('<%= ddtCardinal2.ClientID %>');
            const ddtUbicaciones2 = document.getElementById('<%= ddtUbicaciones2.ClientID %>');
            const txtTextoNumero3 = document.getElementById('<%= txtTextoNumero3.ClientID %>');

            const txtResultado = document.getElementById('<%= txtResultado.ClientID %>');

            // Trata "Seleccione" o vacío como sin valor
            function normalizarCombo(valor) {
                if (!valor) return "";
                const v = valor.trim().toUpperCase();
                return (v === "SELECCIONE" || v === "SELECCIONAR" || v === "SELECCION") ? "" : v;
            }

            function actualizarResultado() {
                const TextoNumero = txtTextoNumero.value.trim().toUpperCase();
                const Ubicacion1 = normalizarCombo(ddtUbicaciones.value.toUpperCase());
                const Cardinal1 = normalizarCombo(ddtCardinal1.value.toUpperCase());
                const TextoNumero2 = txtTextoNumero2.value.trim().toUpperCase();
                const Numero1 = txtNumero1.value.trim().toUpperCase();
                const Cardinal2 = normalizarCombo(ddtCardinal2.value.toUpperCase());
                const Ubicacion2 = normalizarCombo(ddtUbicaciones2.value.toUpperCase());
                const TextoNumero3 = txtTextoNumero3.value.trim().toUpperCase();

                //txtResultado.value = Ubicacion1 && nombre && Cardinal1 ? `${Ubicacion1} ${nombre} ${Cardinal1}` : Ubicacion1 || nombre || Cardinal1;

                // Armamos el texto solo con campos que tengan valor
                const partes = [];
                if (Ubicacion1) partes.push(Ubicacion1);
                if (TextoNumero) partes.push(TextoNumero);
                if (Cardinal1) partes.push(Cardinal1);
                if (TextoNumero2) partes.push(TextoNumero2);
                if (Numero1) partes.push(Numero1);
                if (Cardinal2) partes.push(Cardinal2);
                if (Ubicacion2) partes.push(Ubicacion2);
                if (TextoNumero3) partes.push(TextoNumero3);
                //if (documento) partes.push(`Doc: ${documento}`);

                txtResultado.value = partes.join("  ");
                document.getElementById('<%= hfDireccionCompleta.ClientID %>').value = txtResultado.value;
                document.getElementById('<%= txtResultadoModal.ClientID %>').value = txtResultado.value;
            }

            // Eventos
            txtTextoNumero.addEventListener('input', actualizarResultado);
            ddtUbicaciones.addEventListener('change', actualizarResultado);
            ddtCardinal1.addEventListener('change', actualizarResultado);
            txtTextoNumero2.addEventListener('input', actualizarResultado);
            txtNumero1.addEventListener('input', actualizarResultado);
            ddtCardinal2.addEventListener('change', actualizarResultado);
            ddtUbicaciones2.addEventListener('change', actualizarResultado);
            txtTextoNumero3.addEventListener('input', actualizarResultado);
        });
</script>

<div class="row">
    <div class="col-md-12 col-lg-12">
        <div class="form-group">
            <div class="input-group">
                <asp:TextBox ID="txtResultado" runat="server" CssClass="form-control" ReadOnly="true" />
                <span class="input-group-append">
                    <button type="button" class="btn btn-info btn-flat" data-toggle="modal" data-target="#myModal">
                        <i class="fas fa-plus"></i>
                        <span>Dirección Residencia</span>

                    </button>
                </span>
            </div>
        </div>
    </div>
</div>


<div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel"
    aria-hidden="true">
    <div class="modal-dialog modal-lg modal-dialog-centered">
        <div class="modal-content shadow">
            <div class="modal-header modal-header bg-dark text-white">
                <h5 class="modal-title text-bold">Normalizar Dirección </h5>
            </div>
            <div class="modal-body">                
                <h6 class="text-uppercase text-muted">Datos principales</h6>
                <hr />
                <div class="row">
                    <asp:HiddenField ID="hfDireccionCompleta" runat="server" />

                    <div class="col-md-3 col-lg-3 input-group-sm">
                        <label class="control-label">Tipo Via</label>
                        <!-- DropDownList (ej: Rol) -->
                        <asp:DropDownList ID="ddtUbicaciones" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3 col-lg-3 input-group-sm">
                        <label class="control-label">Número / Letra principal</label>
                        <!-- Campo de texto (ej: Nombre) -->
                        <asp:TextBox ID="txtTextoNumero" runat="server" AutoComplete="Off"
                            ToolTip="Números y Letras" CssClass="form-control input-sm" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                    </div>
                    <div class="col-md-2 col-lg-2 input-group-sm">
                        <label class="control-label">Cardinal</label>
                        <!-- DropDownList (ej: Rol) -->
                        <asp:DropDownList ID="ddtCardinal1" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-4 col-lg-4 input-group-sm">
                        <label class="control-label">Número siguiente</label>
                        <asp:TextBox ID="txtTextoNumero2" runat="server" AutoComplete="Off"
                            ToolTip="Números ó Letras" CssClass="form-control input-sm" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                    </div>
                </div>

                <div class="row mt-2">
                    <div class="col-md-3 col-lg-3 input-group-sm">
                        <label class="control-label">Número final</label>
                        <asp:TextBox ID="txtNumero1" runat="server"  AutoComplete="Off"
                            ToolTip="Números ó Letras" CssClass="form-control input-sm" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                    </div>
                    <div class="col-md-2 col-lg-2 input-group-sm">
                        <label class="control-label">Cardinal</label>
                        <asp:DropDownList ID="ddtCardinal2" runat="server" CssClass="form-control">                            
                        </asp:DropDownList>
                    </div>
                    
                </div>
                <hr />
                <h6 class="mt-3 text-uppercase text-muted">Complemento</h6>
                <hr />
                <div class="row">
                    <div class="col-md-3 col-lg-3 input-group-sm">
                        <label class="control-label">Tipo complemento</label>
                        <!-- DropDownList (ej: Rol) -->
                        <asp:DropDownList ID="ddtUbicaciones2" runat="server" CssClass="form-control">                            
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-4 col-lg-4 input-group-sm">
                        <label class="control-label">Detalle</label>
                        <asp:TextBox ID="txtTextoNumero3" runat="server" AutoComplete="Off"
                            ToolTip="Números ó Letras" CssClass="form-control input-sm" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                    </div>
                </div>
                <hr />
                <div class="row">
                    <div class="col-md-12 col-lg-12">
                        <label class="control-label">Dirección Generada</label>
                        <asp:TextBox ID="txtResultadoModal" runat="server" CssClass="direccion-output form-control" ReadOnly="true" />
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-default" data-dismiss="modal">Cerrar</button>

            </div>
        </div>
    </div>
</div>