<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterCoordinador.master" AutoEventWireup="true" CodeFile="GenerarDatos.aspx.cs" Inherits="master_Default" %>

<%@ Register Src="../../controls/Message.ascx" TagName="Message" TagPrefix="uc1" %>
<%@ Register Src="../../controls/MessageAlert.ascx" TagName="MessageAlert" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="content-header">
        <div class="container-fluid">
            <div class="row mb-2">
                <div class="col-sm-6">
                    <h1>Consultar Datos de Afiliacion e Inclusión</h1>
                </div>
            </div>
        </div>
        <!-- /.container-fluid -->
    </section>

    <uc1:Message ID="Message1" runat="server" />
    <uc2:MessageAlert ID="MessageAlert1" runat="server" />

    <div class="row">
        <div class="col-md-8 col-lg-8">
            <div class="card card-blue card-outline">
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
                            <%--<h5>
                            <small class="Sub-heading">Las columnas del archivo deben estar separado por 
                            Tabulador - Extension permitida: (.csv)</small>
                        </h5>--%>
                        </div>
                    </div>
                </div>
                <div class="row table-bordered table-danger">
                    <div class="col-md-2 col-lg-2">
                        <div class="text-bold text-center">IdTable</div>
                    </div>
                </div>
            </div>
            <div class="card-footer">
                <asp:Button ID="btnProcesar" runat="server" Text="Consultar Datos" CssClass="btn btn-primary btn-block" OnClick="btnProcesar_Click" />                
            </div>
        </div>
        </div>
        <div class="col-md-4 col-lg-4">
            
            <div class="card card-danger card-outline">
                <div class="card-header">
                    <h3 class="card-title"> Detalle Consultado </h3>
                    <div class=" card-tools pull-right">
                        <asp:Button ID="btnDescargar" runat="server" Text="Descargar Resultado" Visible="false" CssClass="btn btn-danger btn-sm" OnClick="btnDescargar_Click" />
                    </div>  
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-md-12 col-lg-12 table-responsive">
                            <asp:GridView ID="grdDetalle" runat="server" GridLines="None"
                            Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="10" AllowPaging="True" AutoGenerateColumns="False" OnPageIndexChanging="grdDetalle_PageIndexChanging" >
                            <Columns>                                       
                                <asp:BoundField DataField="Id" HeaderText="Id" />
                                <asp:BoundField DataField="NoFormulario" HeaderText="No.Formulario" />
                                <asp:BoundField DataField="NoPaginas" HeaderText="Páginas" />
                            </Columns>
                            <HeaderStyle CssClass="bg-dark" />
                        </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        
        </div>
    </div>
</asp:Content>

