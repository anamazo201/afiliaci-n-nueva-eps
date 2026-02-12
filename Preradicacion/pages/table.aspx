<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPageTable.master" AutoEventWireup="true" CodeFile="table.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../controls/Message.ascx" tagname="Message" tagprefix="uc1" %>
<%@ Register src="../controls/MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-6">
            <h1>Mesa de Control </h1>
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
                Filtro de Busqueda</h3>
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
                        <label class="control-label">Tipo Solicitud</label>
                        <asp:DropDownList ID="drpTipoSolicitud" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Afiliación" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Creación Empresas" Value="6"></asp:ListItem>
                                                       
                            <asp:ListItem Text="Inclusión" Value="3"></asp:ListItem>
                            <asp:ListItem Text="Movilidad" Value="4"></asp:ListItem>
                            <asp:ListItem Text="Reingresos" Value="5"></asp:ListItem>
                          <%--  <asp:ListItem Text="ReInscripción" Value="6"></asp:ListItem>--%>
                            <asp:ListItem Text="SAT" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-red" ValidationGroup="consulta"
                        ErrorMessage="Tipo solicitud vacia" InitialValue="-1" ControlToValidate="drpTipoSolicitud"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label">Tipo documento</label>
                        <asp:DropDownList ID="drpTipoDocumentoFiltro" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="col-md-2 col-lg-2">
                    <label class="control-label">No.Documento </label>
                    <asp:TextBox ID="txtNoDocumento" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                    
                </div>
                <div class="col-md-2 col-lg-2">
                    <label class="control-label labelNew">F. Radicación Inicial</label>                    
                    <div class="input-group">
                        <div class="input-group-prepend">
                            <span class="input-group-text">
                                <i class="far fa-calendar-alt"></i>
                            </span>
                        </div>
                        <asp:TextBox ID="txtRadicacionIni" runat="server" CssClass="form-control" ToolTip="dd/MM/YYYY" AutoComplete="off" MaxLength="10" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>
                        
                    </div>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="txtRadicacionIni" ToolTip="Fecha Incorrecta"
                        Display="Dynamic" EnableClientScript="true" runat="server"
                         ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                        SetFocusOnError="true" CssClass="input-sm text-red"> * </asp:RegularExpressionValidator>
                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" CssClass="text-red" ValidationGroup="consulta"
                        ErrorMessage="Campo vacio" ControlToValidate="txtRadicacionIni"></asp:RequiredFieldValidator>--%>
                </div>
                <div class="col-md-2 col-lg-2">
                    <label class="control-label labelNew">F. Radicación Final</label>                    
                    <div class="input-group">
                        <div class="input-group-prepend">
                            <span class="input-group-text">
                                <i class="far fa-calendar-alt"></i>
                            </span>
                        </div>
                        <asp:TextBox ID="txtRadicacion" runat="server" CssClass="form-control" ToolTip="dd/MM/YYYY" AutoComplete="off" MaxLength="10" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>
                    </div>
                    <asp:RegularExpressionValidator ID="DateValidator" ControlToValidate="txtRadicacion" ToolTip="Fecha Incorrecta"
                        Display="Dynamic" EnableClientScript="true" runat="server"
                         ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                        SetFocusOnError="true" CssClass="input-sm text-red"> * </asp:RegularExpressionValidator>
                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" CssClass="text-red" ValidationGroup="consulta"
                        ErrorMessage="Campo vacio" ControlToValidate="txtRadicacion"></asp:RequiredFieldValidator>--%>
                </div>

                <div class="col-md-2 col-lg-2">
                    <br />
                    <asp:Button ID="btnConsultar" runat="server" Text="Consultar"
                        ValidationGroup="consulta" CssClass="btn btn-info" OnClick="btnConsultar_Click" />
                </div>

            </div>


        </div>
    </div>


    <div class="card card-info card-outline">
        <div class="card-header">
            <h3 class="card-title">
                <i class="fas fa-edit"></i>Filtro de Busqueda</h3>
            <asp:Label ID="lblCantidad" runat="server" Text="" CssClass="badge badge-warning"></asp:Label>
            <div class=" card-tools pull-right">
                <asp:Button ID="btnDescargar" runat="server" Text="Descargar" CausesValidation="false" CssClass="btn btn-danger btn-sm" OnClick="btnDescargar_Click" />
            </div>
            <%--<div class="card-tools">
                <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                    <i class="fas fa-minus"></i>
                </button>
            </div>--%>
        </div>

        <div class="card-body">
            <%--<div class="row" id="rwEstado" runat="server">
                     <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label">Estado</label>
                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="col-md-2 col-lg-2">
                    <label class="control-label">No.Documento </label>
                    <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                    
                </div>

                <div class="col-md-4 col-sm-12">
                    <div class="col-12">
                        <div class="box box-info">
                        <div class="box-header with-border">
                            <h3 class="box-title"> Orden de Actividades por asignar</h3>
                            </div>
            
                            <div class="box-body">
                                <div class="row">
                                    <div class="col-md-12 col-sm-12">
                                        <div class="form-group">
                                            <asp:ListBox ID="lstAPorAsignar" runat="server" Width="100%" Height="300px" CssClass="form-control"
                                                        AutoPostBack="True" SelectionMode="Multiple"></asp:ListBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>--%>
            <div class="row">
                <div class="col-md-12 col-lg-12">
                    <asp:GridView ID="grAnexos" runat="server" GridLines="None"
                        Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="10" AllowPaging="True"
                        AutoGenerateColumns="False" OnRowCommand="grAnexos_RowCommand" OnPageIndexChanging="grAnexos_PageIndexChanging" OnRowDataBound="grAnexos_RowDataBound" OnRowCreated="grAnexos_RowCreated">
                        <Columns>
                            <%--<asp:TemplateField>
                            <ItemTemplate>
                                <asp:ImageButton ID="ImageButton2" runat="server" 
                                    CommandArgument='<%# Eval("soporte") %>' CommandName="Visualiza" 
                                    ImageUrl="~/dist/img/adobe16.jpg" ToolTip="Visualizar Anexo" />
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                            <%--<asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Button ID="btn3" runat="server" Text="Seleccionar" CssClass="btn btn-primary btn-block btn-sm"
                                        CommandArgument='<%# Eval("Id") %>' CommandName="Seleccionar"
                                        ToolTip="Visualizar Anexo" />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Button ID="btn2" runat="server" Text="Descargar Anexo" CssClass="btn btn-block btn-success btn-sm"
                                        CommandArgument='<%# Eval("soporte") %>' CommandName="Visualiza"
                                        ToolTip="Visualizar Anexo" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="CodigoAsesor" HeaderText="Código Asesor" />
                            <asp:BoundField DataField="Solicitud" HeaderText="Solicitud" />
                            <asp:BoundField DataField="TipoDocumento" HeaderText="Tipo Documento" />
                            <asp:BoundField DataField="NumeroDocumento" HeaderText="No.Documento" />
                            <asp:BoundField DataField="FechaRadicacion" HeaderText="Fecha Radicación" />
                            <asp:BoundField DataField="TipoReingreso" HeaderText="Tipo Reingreso" />
                        </Columns>
                        <HeaderStyle CssClass="bg-dark" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
