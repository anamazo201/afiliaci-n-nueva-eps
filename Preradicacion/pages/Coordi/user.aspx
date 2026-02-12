<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterCoordinador.master" AutoEventWireup="true" CodeFile="user.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../../controls/ctrusers.ascx" tagname="ctrusers" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ctrusers ID="ctrusers1" runat="server" />
</asp:Content>

