<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="Grafico.aspx.cs" Inherits="master_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript" src="https://www.gstatic.com/charts/loader.js">        
    </script>

    <%--<script type="text/javascript">
        google.charts.load("current", { packages: ["corechart"] });
        google.charts.setOnLoadCallback(drawChart);

        function drawChart() {
            var data = google.visualization.arrayToDataTable(<%=ObtenerDatos(Session["Valor"].ToString())%>)
            //var data = google.visualization.arrayToDataTable([
            //    ['Task', 'Hours per Day'],
            //    ['Work', 11],
            //    ['Eat', 2],
            //    ['Commute', 2],
            //    ['Watch TV', 2],
            //    ['Sleep', 7]
            //]); 
            var options = {
                title: 'TOP 10 ZONAL',
                //backgroundColor: { fill: "white" },
                //is3D: true,
                //pieHole: 0.4,
                width: 800,
                height: 400,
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
    </script>--%>

    <script type="text/javascript">
        //google.charts.load("current", { packages: ["corechart"] });
        google.charts.load('current', { 'packages': ['bar'] });
        google.charts.setOnLoadCallback(drawChartBar1);

        function drawChartBar1() {

            var data2 = google.visualization.arrayToDataTable(<%=ObtenerDatos()%>)
            //var data2 = google.visualization.arrayToDataTable([
            //    ['Asesor', 'Cantidad'],
            //    ['Yury Caterine Franco', 50],
            //    ['Juan Felipe Restrepo Franco', 30],
            //    ['Sara Lucia Restrepo Franco', 22],
            //    ['Hilda Lopez', 14],
            //    ['Gabriel Franco', 10]                            
            //]);


            //var optionsbar = {
            //    title: "Cantidad Preradicación por Asesor",
                
            //    //width: 700,
            //    //height: 800,
            //    legend: { position: "none" },
            //};

            var options = {
                chart: {
                   
                    title: 'Cantidad Preradicación por Asesor',
                    subtitle: 'Sales, Expenses, and Profit: 2014-2017',
                },
                bars: 'horizontal' // Required for Material Bar Charts.
            };

            //var chartbar = new google.visualization.Bar(document.getElementById('piechart_3d'));
            var chart = new google.charts.Bar(document.getElementById('piechart_3d'));

            chart.draw(data2, google.charts.Bar.convertOptions(options));
            //chartbar.draw(data2, optionsbar);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row">
        <div class="col-md-8 col-lg-8">
            <div class="card card-blue card-outline">
                <div class="card-header">
                    <h3 class="card-title"> <i class="fas fa-magic"></i> SEGUIMIENTO DE ZONAS</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                            <i class="fas fa-minus"></i>
                        </button>
                    </div>
                </div>
                <!-- /.card-header -->
                <div class="card-body">
                    <div class="col-md-12 col-lg-12">
                        <div id="piechart_3d" style="width: 800px; height: 400px;"></div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-md-4 col-lg-4">
            <div class="card card-cyan card-outline">
                <div class="card-header">
                    <h3 class="card-title">SEGUIMIENTO DE ZONAS</h3>
                </div>
                <!-- /.card-header -->
                <div class="card-body">
                </div>
            </div>
        </div>
    </div>
</asp:Content>

