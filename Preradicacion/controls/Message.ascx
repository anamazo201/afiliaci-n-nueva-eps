<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Message.ascx.cs" Inherits="Controls_Message" %>
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <div class="alert alert-success alert-dismissible" runat="server" id="alert" visible="false">
            <button type="button" class="close" data-dismiss="alert" aria-hidden="true">×</button>
            <h5><i class="icon fas fa-check"></i> Información</h5>
            <asp:Label ID="lblMensaje" runat="server" Text="Mensaje"></asp:Label>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>