<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ctrModalAfiliacion.ascx.cs" Inherits="controls_AFE_ctrModalAfiliacion" %>

<link href="../../dist/css/ModalAfiliacion.css" rel="stylesheet" />
<script src="../../dist/js/ModalAfiliacion.js"></script>
<!-- Panel de overlay -->
<asp:Panel ID="pnlBackdrop" runat="server" CssClass="miModal-backdrop" Style="display: none">
    <!-- Contenedor del modal -->
    <div class="miModal-container">
        <div class="miModal-header">
            <h3>
                <asp:Literal ID="litTitulo" runat="server" /></h3>
            <button type="button" class="miModal-close" onclick="ModalAfiliacion.hide();">&times;</button>
        </div>
        <div class="miModal-body">
            <asp:Literal ID="litMensaje" runat="server" />
        </div>
        <div class="miModal-footer">
            <asp:Button ID="btnAccion" runat="server" CssClass="miModal-btn" OnClick="btnAccion_Click" />
        </div>
    </div>
</asp:Panel>
