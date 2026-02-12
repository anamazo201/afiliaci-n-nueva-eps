<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterGerenteComercial.master" AutoEventWireup="true" CodeFile="DashboardXAsesor.aspx.cs" Inherits="master_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript" src="https://www.gstatic.com/charts/loader.js">        
    </script>
    <script type="text/javascript">
        google.charts.load('current', { 'packages': ['bar'] });
        google.charts.setOnLoadCallback(drawChartBar1);

        function drawChartBar1() {

            var data2 = google.visualization.arrayToDataTable(<%=ObtenerDatosZonalXAsesor()%>)

            var options = {
                chart: {
                    title: 'Cantidad PreRadicación por Asesor',
                    subtitle: 'Top 10 de Radicación',
                },
                bars: 'horizontal' // Required for Material Bar Charts.
            };

            //var chartbar = new google.visualization.Bar(document.getElementById('piechart_3d'));
            var chart = new google.charts.Bar(document.getElementById('bar'));

            chart.draw(data2, google.charts.Bar.convertOptions(options));
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-8">
            <h1>Dashboard Por Asesor</h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>
    <div class="row">
        <div class="col-md-9 col-lg-9">
            <div class="card card-green card-outline">
                <div class="card-header">
                    <h3 class="card-title"><i class="fas fa-magic"></i>SEGUIMIENTO POR ASESOR</h3>

                    <div class="card-tools">
                        <div class="input-group">
                            <asp:DropDownList ID="drpTipoZona" runat="server" CssClass="form-control form-control-sm">
                                <asp:ListItem Text="Independiente" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Pensionado" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Dependiente" Value="3"></asp:ListItem>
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
                        <div id="bar" style="width: 800px; height: 400px;"></div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-md-3 col-lg-3">
            <div class="card card-danger card-outline">
                <div class="card-header">
                    <h3 class="card-title">ASESORES:
                        <asp:Label ID="lblZona" runat="server" Text="" CssClass="form-control-sm text-bold text-uppercase"></asp:Label>
                    </h3>
                </div>
                <!-- /.card-header -->
                <div class="card-body">
                    <div class="row">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="grdZonalXAsesor" runat="server" GridLines="None"
                                    Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="10" Font-Size="14px" AllowPaging="True"
                                    AutoGenerateColumns="False" OnPageIndexChanging="grdZonalXAsesor_PageIndexChanging">
                                    <Columns>
                                       <asp:TemplateField HeaderText = "Asesor" ItemStyle-Width="100%">
                                        <ItemTemplate>
                                            <asp:HyperLink runat="server" NavigateUrl='<%# Eval("IdAsesor", "../Gte/DashboardXDetalleAsesor.aspx?IdAsesor={0}") %>'
                                                Text='<%# Eval("Asesor") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                        <%--<asp:BoundField DataField="Asesor" HeaderText="Asesor" />--%>
                                        <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" />
                                         
                                        <%-- <asp:BoundField DataField="IdZonal" HeaderText="Cantidad" />--%>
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

