<%@ Page Title="" Language="C#" MasterPageFile="~/master/ViewTipificacion.master" AutoEventWireup="true" CodeFile="Ask.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../../Controls/Message.ascx" tagname="Message" tagprefix="uc3" %>

<%@ Register src="../../Controls/MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style type="text/css">
        #Background  
        {
          position: fixed;
          z-index: 100000;
          top: 0px;
          left: 0px;
          right: 0px;
          overflow: hidden;
          padding:0;
          margin:0;
          bottom: 0px;
            background-color: #F0F0F0; 
            filter: alpha(opacity=80); 
            opacity: 0.8; 
            
        }
        #Progress
        {
            position:fixed;
            top:40%;
            left:40%;
            height:20%;
            width:25%;
            z-index:100001;
            background-color: #FFFFFF; 
            border:1px solid Gray;
            background-image:url('../img/loading.gif');
            background-repeat:no-repeat;
            background-position:center;
            
            }
    </style>
    <br />
     <uc3:Message ID="Message1" runat="server" />
     <uc1:MessageAlert ID="MessageAlert1" runat="server" />

    <div class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-6">
            <h1 class="m-0">
                <asp:Label ID="lblUsuario" runat="server" Text="" CssClass="text-bold"></asp:Label> Pedir Producción </h1>
          </div><!-- /.col -->
          
        </div><!-- /.row -->
      </div><!-- /.container-fluid -->
    </div>

    <div class="card mb-4 py-3 border-left-info">
        <div class="card-body">
            <h4>Bienvenido!</h4>
            Para solicitar producción de clic sobre botón <b> Solicitar Producción.</b>
        </div>
    </div>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate> 
                <asp:Button ID="btnPedir" runat="server" Text="SOLICITAR PRODUCCIÓN" 
                    CssClass="btn btn-dark btn-info btn-user btn-block" OnClick="btnPedir_Click" />
                <br />
                
        </ContentTemplate>
    </asp:UpdatePanel>
 
   
&nbsp;<asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
        <ProgressTemplate>
            <div id="Background">
                <div id ="Progress">
                    <h6>
                        <p style="text-align:center; font-size:12px">
                            <b> Consultando producción disponible, espere por favor...</b>
                        </p>
                    </h6>
                </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
</asp:Content>

