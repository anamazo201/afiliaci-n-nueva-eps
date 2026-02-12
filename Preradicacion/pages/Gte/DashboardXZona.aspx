<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterGerenteComercial.master" AutoEventWireup="true" CodeFile="DashboardXZona.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../../controls/ctrZonalGrafica.ascx" tagname="ctrZonalGrafica" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-8">
            <h1>Dashboard Por Zona</h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>

    <uc1:ctrZonalGrafica ID="ctrZonalGrafica1" runat="server" />
</asp:Content>

