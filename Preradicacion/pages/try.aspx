<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="try.aspx.cs" Inherits="master_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
   <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-6">
            <h1>Error Page</b></h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>
    <br /><br /><br />    
      <div class="error-page">
        <h2 class="headline  text-warning"> 404</h2>
        <div class="error-content">
          <h3><i class="fas fa-exclamation-triangle text-warning"></i> Oops! La página no se encuentra.</h3>
          <p>
               No pudimos encontrar la página que estaba buscando o no tienes acceso. Mientras tanto, puede volver al <a href="dashboard.aspx">panel de control.</a>            
          </p>
        </div>        
      </div>
</asp:Content>

