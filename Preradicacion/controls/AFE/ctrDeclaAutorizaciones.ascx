<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ctrDeclaAutorizaciones.ascx.cs" Inherits="controls_AFE_ctrDeclaAutorizaciones" %>

<%--<div class="card shadow-sm p-3">--%>

<asp:Repeater ID="rptDeclaraciones" runat="server" OnItemDataBound="rptDeclaraciones_ItemDataBound">
    <ItemTemplate>
        <div class="form-check mb-2">
            <input runat="server" id="chkDeclaracion" type="checkbox" class="form-check-input" />
            <label class="form-check-label" for="chkDeclaracion">
                <asp:Label ID="lblNumero" runat="server" Text='<%# Eval("Numero") %>' Font-Bold="true" />.
                <asp:Label ID="lblTexto" runat="server" Text='<%# Eval("Texto") %>' />
            </label>
        </div>
    </ItemTemplate>
</asp:Repeater>
  
