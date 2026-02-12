<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterGerenteComercial.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="master_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-8">
            <h1>Dashboard General </h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>

    <div class="col-md-3 col-sm-6 col-12">
            <div class="info-box bg-success">
                <span class="info-box-icon"><i class="far fa-bookmark"></i></span>
                <div class="info-box-content">
                    <span class="info-box-text">Total Radicados</span> <span class="info-box-number"><asp:Label ID="lblTotalProcesados" runat="server" Text="0"></asp:Label></span>
                    <div class="progress">
                        <div class="progress-bar" style="width: 70%">
                        </div>
                    </div>
                    <span class="progress-description">Cantidad de Formularios </span>
                </div>
                <!-- /.info-box-content -->
            </div>
            <!-- /.info-box -->
        </div>

    <div class="row">
        <div class="col-md-3 col-sm-12">            
            <div class="card card-info card-outline">
                <div class="card-header">
                    <h3 class="card-title">
                        <i class="fas fa-list-ol"></i> SEGUIMIENTO DE ZONAS</h3>
                </div>
                <!-- /.card-header -->
                <div class="card-body table-responsive p-2">
                    <asp:GridView ID="grdZonal" runat="server" GridLines="None" 
                            Width="100%" CssClass="table table-sm table-bordered table-hover table-responsive-sm text-sm"
                        AutoGenerateColumns="false">
                        <Columns>
                            <asp:BoundField DataField="Nombre" HeaderText="ZONAL" />
                            <asp:BoundField DataField="Cantidad" HeaderText="CANTIDAD" />
                        </Columns>
                        <HeaderStyle CssClass="bg-green" />
                </asp:GridView>
                </div>
                <div class="card-footer text-center">
                    <a href="DashboardXZona.aspx">Ver Zonas</a>
                    </div>
            </div>
                
        </div>
        <div class="col-md-4 col-sm-12">            
            <div class="card card-dark card-outline">
                <div class="card-header">
                    <h3 class="card-title">
                        <i class="fas fa-tag"></i> SEGUIMIENTO - <asp:Label ID="lblZona" runat="server" Text="" CssClass="form-control-sm text-bold text-uppercase"></asp:Label></h3>
                </div>
                <!-- /.card-header -->
                <div class="card-body table-responsive p-2">
                    <asp:GridView ID="grdAsesores" runat="server" GridLines="None" 
                            Width="100%" CssClass="table table-sm table-bordered table-hover table-responsive-sm text-sm"
                        AutoGenerateColumns="false">
                        <Columns>
                            <asp:BoundField DataField="Asesor" HeaderText="ASESOR" />
                            <asp:BoundField DataField="Cantidad" HeaderText="CANTIDAD" />
                        </Columns>
                        <HeaderStyle CssClass=" bg-dark" />
                </asp:GridView>
                </div>
                <div class="card-footer text-center">
                    <a href="DashboardXAsesor.aspx?IdZonal=35">Ver Asesores</a>
                    </div>
            </div>                
        </div>
        <div class="col-md-5 col-sm-12">            
            <div class="card card-indigo card-outline">
                <div class="card-header">
                    <h3 class="card-title">
                        <i class="fas fa-tag"></i> SEGUIMIENTO - <asp:Label ID="lblZona2" runat="server" Text="" CssClass="form-control-sm text-bold text-uppercase"></asp:Label></h3>
                </div>
                <!-- /.card-header -->
                <div class="card-body table-responsive p-2">
                    <asp:GridView ID="grdAsesores2" runat="server" GridLines="None" 
                            Width="100%" CssClass="table table-sm table-bordered table-hover table-responsive-sm text-sm"
                        AutoGenerateColumns="false">
                        <Columns>
                            <asp:BoundField DataField="Asesor" HeaderText="ASESOR" />
                            <asp:BoundField DataField="Cantidad" HeaderText="CANTIDAD" />
                        </Columns>
                        <HeaderStyle CssClass="bg-indigo" />
                </asp:GridView>
                </div>
                <div class="card-footer text-center">
                    <a href="DashboardXAsesor.aspx?IdZonal=36">Ver Asesores</a>
                    </div>
            </div>                
        </div>
    </div>
</asp:Content>

