<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="DatosComplementarios.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../../controls/AFE/ctrContacto.ascx" tagname="ctrContacto" tagprefix="uc1" %>

<%@ Register src="../../controls/Message.ascx" tagname="Message" tagprefix="uc2" %>
<%@ Register src="../../controls/MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc3" %>

<%@ Register src="../../controls/AFE/ctrTitle.ascx" tagname="ctrTitle" tagprefix="uc4" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    
    <%--<div class="callout callout-info">       
        <h4>SISTEMA DE AFILIACIÓN TRANSACCIONAL (SAT)</h4>
        <p>Bienvenido a <span class="text-bold">SAT</span>, sistema que te permite registrar tus solicitudes de afiliaciones de manera rápida y segura. </p>
    </div>--%>
    <uc4:ctrTitle ID="ctrTitle1" runat="server" />
    
    <uc2:Message ID="Message1" runat="server" />
    <uc3:MessageAlert ID="MessageAlert1" runat="server" />

    <div class="card card-primary" style="width: 100%" >
        <div class="card-header">
            <h3 class="card-title text-bold">Diligenciamiento de Datos Complementarios
            </h3>
        </div>
        <%-- VALIDACIÓN DATOS DE CONTACTO - COTIZANTE--%>
        <div class="card-body">
            <uc1:ctrContacto ID="ctrContacto1" runat="server" />
        </div>
        <div class="card-footer">
             <div class="text-right">
                <asp:Button ID="btnAtras" runat="server" Text="Atras" class="btn btn-dark" OnClick="btnAtras_Click" />
                <asp:Button ID="btnContinuar" runat="server" ValidationGroup="Datoscomplementarios" Text="Continuar" class="btn btn-success" OnClick="btnContinuar_Click" />
            </div>
        </div>
   </div>
</asp:Content>

