<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterCoordinador.master" AutoEventWireup="true" CodeFile="AddProduction.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../../controls/Message.ascx" tagname="Message" tagprefix="uc1" %>
<%@ Register src="../../controls/MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-3">
          <div class="col-sm-8">
            <h1>Cargar y Actualizar Producción de Afiliacion e Inclusión</h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>

    <uc1:Message ID="Message1" runat="server" />
    <uc2:MessageAlert ID="MessageAlert1" runat="server" />

    <div class="card card-secondary card-outline">
        <div class="card-header">
            <h3 class="card-title">
            <i class="fas fa-edit"></i>
                Cargar Archivo Plano</h3>
            <div class="card-tools">
                <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                    <i class="fas fa-minus"></i>
                </button>
            </div>
        </div>

        <div class="card-body">
            <div class="row">
                 <div class="col-md-12 col-lg-12">
                    <div class="form-group">
                       <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" />
                        <h5>
                            <small class="Sub-heading">Las columnas del archivo deben estar separado por 
                            Tabulador - Extension permitida: (.csv)</small>
                        </h5>
                    </div>
                </div>
            </div>
            <div class="row table-bordered table-info">
                <div class="col-md-2 col-lg-2">
                      <div class="text-bold text-center">IdTable |</div>
                </div>
                <div class="col-md-2 col-lg-2">
                      <div class="text-bold text-center">NoLote |</div>
                </div>
                <div class="col-md-2 col-lg-2">
                      <div class="text-bold text-center">No.Radicacion |</div>
                </div>
                <div class="col-md-2 col-lg-2">
                      <div class="text-bold text-center">Fecha Radicación |</div>
                </div>
                <div class="col-md-2 col-lg-2">
                      <div class="text-bold text-center">No. Formulario |</div>
                </div>
            </div>
        </div>
        <div class="card-footer">            
             <asp:Button ID="btnProcesar" runat="server" Text="Procesar Producción" OnClientClick="return confirm('¿Realmente desea Procesar el archivo?')" CssClass="btn btn-dark" OnClick="btnProcesar_Click" />
            <asp:Button ID="btnDescargar" runat="server" Text="Descargar Resultado" Visible ="false" CssClass="btn btn-success" OnClick="btnDescargar_Click" />
        </div>
    </div>
</asp:Content>

