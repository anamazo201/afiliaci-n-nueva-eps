<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ctrZonalGrafica.ascx.cs" Inherits="controls_ctrZonalGrafica" %>

<script type="text/javascript" src="https://www.gstatic.com/charts/loader.js">        
    </script>

    <script type="text/javascript">
        google.charts.load("current", { packages: ["corechart"] });
        google.charts.setOnLoadCallback(drawChart);

        function drawChart() {
            var data = google.visualization.arrayToDataTable(<%=ObtenerDatosZonal()%>)
            //var data = google.visualization.arrayToDataTable([
            //    ['Task', 'Hours per Day'],
            //    ['Work', 11],
            //    ['Eat', 2],
            //    ['Commute', 2],
            //    ['Watch TV', 2],
            //    ['Sleep', 7]
            //]); 
            var options = {
                title: 'GRAFICA TOP 10 DE ZONAS',
                //backgroundColor: { fill: "white" },
                is3D: true,
                //pieHole: 0.4,
                //width: 900,
                //height: 400,
                //legend: { position: "labeled" }
            };
            //var optionsbar = {
            //    title: "Density of Precious Metals, in g/cm^3",
            //    width: 700,
            //    height: 600,

            //    legend: { position: "none" },
            //};

            var chart = new google.visualization.PieChart(document.getElementById('piechart_3d'));
            chart.draw(data, options);
            //var chartbar = new google.visualization.BarChart(document.getElementById('BarChart'));
            //chart.draw(data, optionsbar);
        }
    </script>

<div class="row">
    <div class="col-md-9 col-lg-9">
        <div class="card card-blue card-outline">
            <div class="card-header">
                <h3 class="card-title"> <i class="fas fa-magic"></i> SEGUIMIENTO DE ZONAS</h3>
                <div class="card-tools">
                    <div class="input-group">                        
                        <asp:TextBox ID="txtRadicacionIni" runat="server" CssClass="form-control form-control-sm" ToolTip="dd/MM/YYYY" AutoComplete="off" MaxLength="10" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>
                        <asp:TextBox ID="txtRadicacion" runat="server" CssClass="form-control form-control-sm" ToolTip="dd/MM/YYYY" AutoComplete="off" MaxLength="10" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>                                
                        <asp:Button ID="btnFiltrar" runat="server" Text="..." CausesValidation="false" CssClass="btn btn-success btn-sm" OnClick="btnFiltrar_Click" />
                    </div>
                    
                </div>
            </div>
            <!-- /.card-header -->
            <div class="card-body">
                <div class="col-md-12 col-lg-12">
                    <div id="piechart_3d" style="width: 800px; height: 400px;" ></div>
                </div>
            </div>
        </div>
    </div>
    <div class="col-md-3 col-lg-3">
        <div class="card card-cyan card-outline">
            <div class="card-header">
                <h3 class="card-title">SEGUIMIENTO DE ZONAS <span class="badge badge-warning">
                    <asp:Label ID="lblTotal" runat="server" Text=""></asp:Label></span></h3> 
                <div class="card-tools">
                    
                </div>
            </div>
            <!-- /.card-header -->
            <div class="card-body">
                <div class="row">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>                        
                            <asp:GridView ID="grdZonal" runat="server" GridLines="None"
                                Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="10" AllowPaging="True"
                                AutoGenerateColumns="False" OnPageIndexChanging="grdZonal_PageIndexChanging" >
                                <Columns> 
                                    <%-- <asp:BoundField DataField="Nombre" HeaderText="Zonal" />--%>
                                     <asp:TemplateField HeaderText = "Zonal" ItemStyle-Width="100%">
                                        <ItemTemplate>
                                            <asp:HyperLink runat="server" NavigateUrl='<%# Eval("IdZonal", "../pages/Gte/DashboardXAsesor.aspx?IdZonal={0}") %>'
                                                Text='<%# Eval("Nombre") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>                             
                                    <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" />
                                  <%--  <asp:BoundField DataField="IdZonal" HeaderText="Cantidad" />--%>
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