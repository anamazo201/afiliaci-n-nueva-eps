<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterCoordinador.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../../Controls/Message.ascx" tagname="Message" tagprefix="uc3" %>
<%@ Register src="../../Controls/MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc1" %>
<%@ Register assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" namespace="System.Web.UI.DataVisualization.Charting" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <br />
    <uc3:Message ID="Message1" runat="server" />
    <uc1:MessageAlert ID="MessageAlert1" runat="server" />

    <div class="content-header">
        <div class="container-fluid">
            <div class="row mb-2">
                <div class="col-sm-6">
                    <h1 class="m-0">Dashboard </h1>
                </div>               
            </div>
        </div>
    </div>

    <div class="callout callout-info">
        <h5>Bienvenido
            <asp:Label ID="lblUsuario" runat="server" Text="" Font-Bold="true"></asp:Label>
            a Nueva Net! <small class="text-bold">
                        <asp:Label ID="lblPerfil" runat="server" Text=""></asp:Label></small></h5>

        <p>Estado digitación de afiliaciones. </p>
    </div>

    <div class="row">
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
                                <asp:DropDownList ID="drpTipoCaptura" runat="server" CssClass="form-control form-control-sm">
                                    <asp:ListItem Text="Captura 1" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Captura 2" Value="2"></asp:ListItem> 
                                    <asp:ListItem Text="Captura 1 y 2" Value="4"></asp:ListItem> 
                                    <asp:ListItem Text="Validador" Value="3"></asp:ListItem>    
                                </asp:DropDownList>
                                
                                <asp:Button ID="btnFiltrar" runat="server" Text="..." CausesValidation="false" CssClass="btn btn-success btn-sm" OnClick="btnFiltrar_Click"  />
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
     
</asp:Content>

