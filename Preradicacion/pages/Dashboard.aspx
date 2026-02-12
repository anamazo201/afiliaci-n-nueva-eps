<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="master_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <br />
    <div class="callout callout-info">
        <h5>Bienvenido <asp:Label ID="lblUsuario" runat="server" Text="" Font-Bold="true"></asp:Label> a Nueva Net!</h5>

        <p>De acuedo al regimen parametrizado, seleccione el modulo a procesar.</p>
    </div>

    <div class="row">
          <div class="col-12">
            <div class="card card-primary">
              <div class="card-header">
                <h3 class="card-title">Regimen: <asp:Label ID="lblRegimen" runat="server" Text="" Font-Bold="true"></asp:Label></h3>
              </div>
              <!-- /.card-header -->
              <div class="card-body">
                  <div class="row">
                      <div class="col-md-1 col-lg-1">
                          
                      </div>
                      <div class="col-md-3 col-lg-3">
                          <asp:Button ID="btnSAT" runat="server" Text="SAT" 
                                CssClass="btn btn-block btn-primary btn-lg" OnClick="btnSAT_Click" />
                      </div>
                       <div class="col-md-3 col-lg-3">
                          <asp:Button ID="btnAfiliacion" runat="server" Text="AFILIACIÓN" 
                                CssClass="btn btn-block btn-secondary accent-blue btn-lg" OnClick="btnAfiliacion_Click" />
                      </div>
                      <div class="col-md-3 col-lg-3">
                          <asp:Button ID="btnInclusion" runat="server" Text="INCLUSIÓN" 
                                CssClass="btn btn-block btn-success btn-lg" OnClick="btnInclusion_Click" />
                      </div>
                   </div>
                  <br />
                  <div class="row">
                       <%--<div class="col-md-1 col-lg-1">
                          
                      </div>--%>
                       <div class="col-md-3 col-lg-3">
                          <asp:Button ID="btnMovilidad" runat="server" Text="MOVILIDAD" 
                                CssClass="btn btn-block btn-info btn-lg" OnClick="btnMovilidad_Click" />
                      </div>
                      <div class="col-md-3 col-lg-3">
                          <asp:Button ID="btnReingreso" runat="server" Text="REINGRESOS" 
                                CssClass="btn btn-block btn-danger btn-lg" OnClick="btnReingreso_Click" />
                      </div>
                      <div class="col-md-3 col-lg-3">
                          <asp:Button ID="btnCrearEmpresa" runat="server" Text="CREACIÓN DE EMPRESAS" 
                                CssClass="btn btn-block btn-warning btn-lg" OnClick="btnCrearEmpresa_Click" />
                      </div>
                      <div class="col-md-3 col-lg-3">
                          <asp:Button ID="btnReinscripcion" runat="server" Text="REINSCRIPCIÓN" 
                                CssClass="btn btn-block btn-dark btn-lg" OnClick="btnReinscripcion_Click"  />
                      </div>
                    </div>
              </div>
            </div>
          </div>
          <!-- /.col -->
        </div>
</asp:Content>

