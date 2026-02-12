<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MessageAlert.ascx.cs" Inherits="Controls_MessageAlert" %>
<asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <div class="alert alert-danger alert-dismissible" runat="server" id="alert" visible="false">
            <button type="button" class="close" data-dismiss="alert" aria-hidden="true">×</button>
            <h5><i class="icon fas fa-ban"></i> Información</h5>
            <asp:Label ID="lblMensaje" runat="server" Text="Mensaje"></asp:Label>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>