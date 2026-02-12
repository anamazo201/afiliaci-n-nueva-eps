<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ctrTitle.ascx.cs" Inherits="controls_AFE_ctrTitle" %>
 <div class="pt-1"></div>


<div class="callout callout-info">
    <div class="d-flex justify-content-between align-items-start flex-wrap">
        <!-- Izquierda: título y descripción -->       
        <div class="flex-grow-1 pe-3">
            <h4 class="text-bold text-info mb-2">SISTEMA DE AFILIACIÓN Y NOVEDADES DIGITALES</h4>
            <div class="w-100 text-justify">
                <asp:Literal ID="litHtml" runat="server" />
            </div>                
        </div>

        <!-- Derecha: mensaje Régimen -->
        <div class="text-end ms-3">
            <h5 class="mb-0">
                <asp:Label ID="lblRegimen" runat="server" CssClass="" Text="" Font-Size="16px"></asp:Label>
            </h5>
        </div>
    </div>
</div>

