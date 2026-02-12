<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPageTable.master" AutoEventWireup="true" CodeFile="viewformafetable.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../controls/AFE/ctrFiltrarFormularios.ascx" tagname="ctrFiltrarFormularios" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ctrFiltrarFormularios ID="ctrFiltrarFormularios1" runat="server" />
</asp:Content>

