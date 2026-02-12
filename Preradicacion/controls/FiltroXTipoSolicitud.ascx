<%@ Control Language="C#" AutoEventWireup="true" CodeFile="FiltroXTipoSolicitud.ascx.cs" Inherits="controls_FiltroXTipoSolicitud" %>
   <%-- <p class="alert alert-success">
        <i class="fa fa-info-circle fa-lg" aria-hidden="true"></i><strong class="sr-only">Note:</strong> CSS3 animations aren't supported in IE8 - IE9.
    </p>--%>
<div class="card card-info card-outline">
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
                    <label class="control-label">Tipo documento</label>
                    <asp:DropDownList ID="drpTipoDocumentoFiltro" runat="server" CssClass="form-control">
                    </asp:DropDownList>
                </div>
            </div>

            <div class="col-md-2 col-lg-2">
                <label class="control-label">No.Documento </label>
                <asp:TextBox ID="txtNoDocumento" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" CssClass="text-red" ValidationGroup="consulta"
                    ErrorMessage="No. Documento vacio." ControlToValidate="txtNoDocumento"></asp:RequiredFieldValidator>
            </div>
            <div class="col-md-3">
                <label class="control-label labelNew">Fecha Radicación</label>                
                <div class="input-group">
                    <div class="input-group-prepend">
                        <span class="input-group-text">
                            <i class="far fa-calendar-alt"></i>
                        </span>
                    </div>
                    <asp:TextBox ID="txtRadicacion" runat="server" CssClass="form-control" MaxLength="10" onkeyup="mascara(this,'/',patron,true)"></asp:TextBox>
                </div>
                <asp:RegularExpressionValidator ID="DateValidator" ControlToValidate="txtRadicacion" ToolTip="Fecha Incorrecta"
                    Display="Dynamic" EnableClientScript="true" runat="server"
                    ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                    SetFocusOnError="true" CssClass="input-sm text-red"> * </asp:RegularExpressionValidator>
            </div>
            <div class="col-md-3 col-lg-3">
                <br />
                <asp:Button ID="btnConsultar" runat="server" Text="Consultar"
                    ValidationGroup="consulta" CssClass="btn btn-info" OnClick="btnConsultar_Click" />
            </div>
        </div>
        <div class="row">    
            <div class="col-md-12 col-lg-12">
            
                <asp:GridView ID="grAnexos" runat="server" GridLines="None"
                    Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="15" AllowPaging="True" 
                        AutoGenerateColumns="False" OnRowCommand="grAnexos_RowCommand" OnPageIndexChanging="grAnexos_PageIndexChanging" OnRowCreated="grAnexos_RowCreated">
                    <Columns>
                        <%--<asp:TemplateField>
                            <ItemTemplate>
                                <asp:ImageButton ID="ImageButton2" runat="server"
                                    CommandArgument='<%# Eval("soporte") %>' CommandName="Visualiza"
                                    ImageUrl="~/dist/img/adobe16.jpg" ToolTip="Visualizar Anexo" />
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                         <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <asp:Button ID="btnVer" runat="server" Text="Ver" CssClass="btn btn-primary btn-block btn-sm"
                                    CommandArgument='<%# Eval("Id") %>' CommandName="Ver"/>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Button ID="btn2" runat="server" Text="Descargar Anexo" CssClass="btn btn-block btn-success btn-sm"
                                    CommandArgument='<%# Eval("soporte") %>' CommandName="Visualiza" ToolTip="Descargar Anexo" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="TipoDocumento" HeaderText="Tipo Documento" />
                        <asp:BoundField DataField="NumeroDocumento" HeaderText="No. Documento" />
                        <asp:BoundField DataField="FechaRadicacion" HeaderText="Fecha Radicación" />
                    </Columns>
                    <HeaderStyle CssClass="bg-dark" />
                </asp:GridView>
            </div>
        </div>

        <div class="row">    
            <div class="col-md-12 col-lg-12">
            
                <asp:GridView ID="grGrupoFamiliar" runat="server" GridLines="None"
                    Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="10" AllowPaging="True" 
                        AutoGenerateColumns="False" >
                    <Columns>
                        <asp:BoundField DataField="TipoDocumento" HeaderText="Tipo Documento" />
                        <asp:BoundField DataField="NumeroDocumento" HeaderText="No. Documento" />
                        <asp:BoundField DataField="Parentesco" HeaderText="Parentesco" />
                    </Columns>
                    <HeaderStyle CssClass="bg-info" />
                </asp:GridView>
            </div>
        </div>

    </div>
</div>
