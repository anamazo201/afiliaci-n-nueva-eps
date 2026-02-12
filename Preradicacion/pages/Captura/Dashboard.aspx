<%@ Page Title="" Language="C#" MasterPageFile="~/master/ViewCaptura.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../../Controls/Message.ascx" tagname="Message" tagprefix="uc3" %>
<%@ Register src="../../Controls/MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc1" %>

<%@ Register assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" namespace="System.Web.UI.DataVisualization.Charting" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .number  
        {
            display: block !important;
            margin-top: 0.25rem !important;
            font-weight: 700 !important;
            font-size:18px;
            color:black;
        }
   </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <uc3:Message ID="Message1" runat="server" />
    <uc1:MessageAlert ID="MessageAlert1" runat="server" />

    <div class="content-header">
        <div class="container-fluid">
            <div class="row mb-2">
                <div class="col-sm-6">
                    <h1 class="m-0">Dashboard </h1>
                </div>
                <!-- /.col -->

            </div>
            <!-- /.row -->
        </div>
        <!-- /.container-fluid -->
    </div>

    <div class="callout callout-info">
        <h5>Bienvenido
            <asp:Label ID="lblUsuario" runat="server" Text="" Font-Bold="true"></asp:Label>
            a Nueva Net! <small class="text-bold">
                        <asp:Label ID="lblPerfil" runat="server" Text=""></asp:Label></small></h5>

        <p>Estado digitación de afiliaciones. </p>
    </div>

    <div class="row">
          <div class="col-12 col-sm-6 col-md-3">
            <div class="info-box">
              <span class="info-box-icon bg-info elevation-1"><i class="fas fa-cog"></i></span>

              <div class="info-box-content">
                <span class="info-box-text">Producción Sin Captura <small class="text-bold">Pedir</small> </span>
                <span class="info-box-number text-black">
                  <a href="Ask.aspx" class="info-box-number text-black">
                    <asp:Label ID="lblProduccionTotal" runat="server" Text="10" CssClass="number" ToolTip="Pedir Producción"></asp:Label>
                    </a>
                  
                </span>
                  
                  
              </div>
              <!-- /.info-box-content -->
            </div>
            <!-- /.info-box -->
          </div>
          <!-- /.col -->
          <div class="col-12 col-sm-6 col-md-3">
            <div class="info-box mb-3">
              <span class="info-box-icon bg-danger elevation-1"><i class="fas fa-thumbs-up"></i></span>

              <div class="info-box-content">
                <span class="info-box-text">Procesado</span>
                <span class="info-box-number text-black">
                    <asp:Label ID="lblProcesado" runat="server" Text="0" CssClass="number"></asp:Label></span>
              </div>             
            </div>
          </div>                 
        </div>

    
    <div id ="rGrafica" class="row" runat="server" visible="false">
       <div class="col-md-9 col-lg-9">
           <div class="card card-success card-outline">
                <div class="card-header">
                    <h3 class="card-title">
                        <i class="fas fa-pager"></i><span class="info-box-text"> Grafica Cantidad de Radicados <small class="text-bold">Visualiza hasta 8 días atras</small> </span></h3>                          
                        <div class="card-tools pull-right"> 
       
                            <div class="input-group">
                                <div class="input-group-prepend">
                                    <span class="input-group-text">
                                        <i class="far fa-calendar-alt"></i>
                                    </span>
                                </div>
                                <asp:TextBox ID="txtRadicacionIni" runat="server" CssClass="form-control form-control-sm" ToolTip="dd/MM/YYYY" AutoComplete="off" MaxLength="10" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>
                                <asp:DropDownList ID="drpTipoCaptura" runat="server" Visible="false" CssClass="form-control form-control-sm">
                                    <asp:ListItem Text="Captura 1" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Captura 2" Value="2"></asp:ListItem>                                    
                                </asp:DropDownList>
                                
                                <asp:Button ID="btnFiltrar" runat="server" Text="..." CausesValidation="false" CssClass="btn btn-success btn-sm" OnClick="btnFiltrar_Click" />
                            </div>
                        </div>
                </div>
                <div class="card-body">
                   <div class="row">
                        <asp:Chart ID="ChartGraficos" runat="server" CssClass="chart" Width="1000px" Height="350px">
                   </asp:Chart>
                </div>
                </div>
            </div>
        </div>
        <div class="col-md-3 col-lg-3">
            <div class="card card-dark card-outline">
                <div class="card-header">
                    <h3 class="card-title">
                        <i class="fas fa-edit"></i> Consolidado por Fecha</h3>                    
                </div>

                <div class="card-body">                     
                    <asp:GridView ID="grCaptura1" runat="server" GridLines="None"
                        Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="10" AllowPaging="True"
                        AutoGenerateColumns="False" >
                        <Columns>                                      
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha Producción" />
                            <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" />                   
                        </Columns>
                        <HeaderStyle CssClass="bg-dark" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
     
    <div id ="rDigitador" class="row" runat="server" visible="false">
        <div class="col-md-9 col-lg-9">
            <div class="card card-info card-outline">
                <div class="card-header">
                    <h3 class="card-title">
                        <i class="fas fa-edit"></i> <span class="info-box-text">Detalle Producción <small class="text-bold">Contiene Captura 1 y 2</small> </span> </h3>
                        <div class="card-tools pull-right">                                   
                            <asp:Button ID="btnDescargar" runat="server" Text="Descargar Producción" CausesValidation="false" CssClass="btn btn-success btn-sm" OnClick="btnDescargar_Click" />
                        </div>
                </div>

                <div class="card-body"> 
                    
                    <asp:GridView ID="grdDetalleProduccion" runat="server" GridLines="None"
                        Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="10" AllowPaging="True"
                        AutoGenerateColumns="False" OnPageIndexChanging="grdDetalleProduccion_PageIndexChanging" >
                        <Columns>          
                            <asp:BoundField DataField="IdProduccion" HeaderText="IdProduccion" />
                            <asp:BoundField DataField="NoFormulario" HeaderText="No.Formulario" />
                            <asp:BoundField DataField="CantidadCotizante" HeaderText="No.Cotizantes" />                   
                            <asp:BoundField DataField="CantidadBenef" HeaderText="No.Beneficiarios" />
                            <asp:BoundField DataField="FechaEjecucion" HeaderText="Fecha Ejecución" />
                            <asp:BoundField DataField="TipoCaptura" HeaderText="Tipo Captura" />
                        </Columns>
                        <HeaderStyle CssClass="bg-info" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <div id ="rValidador" class="row" runat="server" visible="false">
        <div class="col-md-9 col-lg-9">
            <div class="card card-info card-outline">
                <div class="card-header">
                    <h3 class="card-title">
                        <i class="fas fa-edit"></i> <span class="info-box-text">Detalle Producción <small class="text-bold">Contiene Captura 1 y 2</small> </span> </h3>
                        <div class="card-tools pull-right">                                   
                            <asp:Button ID="Button1" runat="server" Text="Descargar Producción" CausesValidation="false" CssClass="btn btn-success btn-sm" OnClick="btnDescargar_Click" />
                        </div>
                </div>

                <div class="card-body"> 
                    
                    <asp:GridView ID="grdDetalleProduccionValidador" runat="server" GridLines="None"
                        Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="10" AllowPaging="True"
                        AutoGenerateColumns="False" OnPageIndexChanging="grdDetalleProduccionValidador_PageIndexChanging" >
                        <Columns>          
                            <asp:BoundField DataField="IdProduccion" HeaderText="IdProduccion" />
                            <asp:BoundField DataField="NoFormulario" HeaderText="No.Formulario" />
                            <asp:BoundField DataField="CantidadCotizante" HeaderText="No.Cotizantes" />
                            <asp:BoundField DataField="FechaEjecucion" HeaderText="Fecha Ejecución" />
                        </Columns>
                        <HeaderStyle CssClass="bg-info" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

