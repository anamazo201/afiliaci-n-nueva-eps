<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterCoordinador.master" AutoEventWireup="true" CodeFile="Informeproduccion.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../../controls/Informeproduccion.ascx" tagname="Informeproduccion" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">     
    <uc1:Informeproduccion ID="Informeproduccion1" runat="server" />     
</asp:Content>

