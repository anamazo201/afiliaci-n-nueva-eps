<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterCoordinador.master" AutoEventWireup="true" CodeFile="usermasivo.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../../controls/ctrusersmasivo.ascx" tagname="ctrusersmasivo" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ctrusersmasivo ID="ctrusersmasivo1" runat="server" />
</asp:Content>

