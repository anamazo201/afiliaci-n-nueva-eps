<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterGerenteComercial.master" AutoEventWireup="true" CodeFile="DashboardXDetalleAsesor.aspx.cs" Inherits="master_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript" src="https://www.gstatic.com/charts/loader.js"></script>
    <script type="text/javascript">
        google.charts.load('current', { 'packages': ['corechart'] });
        google.charts.setOnLoadCallback(drawChartBar1);

        function drawChartBar1() {

            var data2 = google.visualization.arrayToDataTable(<%=ObtenerDatosZonalXDetalleAsesor()%>)

            var options = {
                title: 'Cantidad diaria',
                hAxis: { title: 'Dia', titleTextStyle: { color: '#333' } },
                vAxis: { minValue: 0 }
            };

            var chart = new google.visualization.AreaChart(document.getElementById('chart_div'));
            chart.draw(data2, options);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-8">
            <h1>Dashboard Producción Diaria</h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>
    <div class="row">
        <div class="col-md-10 col-lg-10">
            <div class="card card-green card-outline">
                <div class="card-header">
                    <h3 class="card-title"><i class="fas fa-magic"></i>ASESOR:<asp:Label ID="lblNombreAsesor" runat="server" Text="" CssClass="form-control-sm text-bold text-uppercase"></asp:Label></h3>

                    <div class="card-tools">
                        <div class="input-group">
                            <asp:DropDownList ID="drpTipoZona" runat="server" CssClass="form-control form-control-sm">                                
                            </asp:DropDownList>
                            <asp:TextBox ID="txtRadicacionIni" runat="server" CssClass="form-control form-control-sm" ToolTip="dd/MM/YYYY" AutoComplete="off" MaxLength="10" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>
                            <asp:TextBox ID="txtRadicacion" runat="server" CssClass="form-control form-control-sm" ToolTip="dd/MM/YYYY" AutoComplete="off" MaxLength="10" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>

                            <asp:Button ID="btnFiltrar" runat="server" Text="..." CausesValidation="false" CssClass="btn btn-success btn-sm" OnClick="btnFiltrar_Click" />
                        </div>
                    </div>
                </div>
                <!-- /.card-header -->
                <div class="card-body">
                    <div class="col-md-12 col-lg-12">
                        <div id="chart_div" style="width: 100%; height: 400px;"></div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-md-2 col-lg-2">
            <div class="card card-danger card-outline">
                <div class="card-header">
                    <h3 class="card-title">
                        <%--<asp:Label ID="lblZona" runat="server" Text="" CssClass="form-control-sm text-bold text-uppercase"></asp:Label>--%>
                        <asp:HyperLink ID="lnkZonal" runat="server"></asp:HyperLink>
                    </h3>
                </div>
                <!-- /.card-header -->
                <div class="card-body">
                    <div class="row">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="grdZonalXDetalleAsesor" runat="server" GridLines="None"
                                    Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="10" Font-Size="14px" AllowPaging="True"
                                    AutoGenerateColumns="False" OnPageIndexChanging="grdZonalXDetalleAsesor_PageIndexChanging" >
                                    <Columns>                                       
                                        <asp:BoundField DataField="Dia" HeaderText="Dia" />
                                        <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" />
                                    </Columns>
                                    <HeaderStyle CssClass="bg-dark" />
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

