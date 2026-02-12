<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="AfilEmpresaGf.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../controls/Message.ascx" tagname="Message" tagprefix="uc1" %>
<%@ Register src="../controls/MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-6">
            <h1>Consulta Grupo Familiar AfilEmpresa </h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>

    <uc1:Message ID="Message1" runat="server" />
    <uc2:MessageAlert ID="MessageAlert1" runat="server" />

    <div class="card card-danger card-outline">
        <div class="card-header">
            <h3 class="card-title">
                <i class="fas fa-edit"></i>
                Filtrar Información</h3>
            <div class="card-tools">
                <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                    <i class="fas fa-minus"></i>
                </button>
            </div>
        </div>
        <div class="card-body">
            <div class="row">
                <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label">Tipo Documento</label>
                        <asp:DropDownList ID="drpTipoDocumentoFiltro" runat="server" CssClass="form-control">                            
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-red" ValidationGroup="consulta"
                        ErrorMessage="Tipo documento vacio" InitialValue="-1" ControlToValidate="drpTipoDocumentoFiltro"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label">No.Documento </label>
                        <asp:TextBox ID="txtNoDocumento" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                    </div>
                </div>
            </div>
        </div>
        <div class="card-footer">
             <asp:Button ID="btnConsultar" runat="server" Text="Consultar Grupo Familiar"
                        ValidationGroup="consulta" CssClass="btn btn-info btn-block" OnClick="btnConsultar_Click" />
        </div>
    </div>

    <div class="card card-info card-outline">
        <div class="card-header">
            <h3 class="card-title">
                <i class="fas fa-edit"></i>Filtro de Busqueda</h3>
        </div>
        <div class="card-body">           
            <div class="row">
                <div class="col-md-12 col-lg-12">
                    <asp:GridView ID="grGF" runat="server" GridLines="None"
                        Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="10" AllowPaging="True"
                        AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField DataField="TID_BDUA" HeaderText="TipoDoc" />
                            <asp:BoundField DataField="IDENTIFIC" HeaderText="No.Documento" />
                            <asp:BoundField DataField="NombreCompleto" HeaderText="Nombre Completo" />
                            <asp:BoundField DataField="FECHANACI" HeaderText="F.Nacimiento" />
                            <asp:BoundField DataField="Sexo" HeaderText="Sexo" />
                            <asp:BoundField DataField="TIPOBEN" HeaderText="Tipo Beneficiario" />
                            <asp:BoundField DataField="PARENTESCO" HeaderText="Parentesco" />
                            <asp:BoundField DataField="Estado" HeaderText="Estado" />
                            <asp:BoundField DataField="CAUSAL_RETIRO" HeaderText="Causal Retiro" />
                            <asp:BoundField DataField="CAUSAL_SUSPENSION" HeaderText="Causal Suspensión" />
                        </Columns>
                        <HeaderStyle CssClass="bg-dark" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

