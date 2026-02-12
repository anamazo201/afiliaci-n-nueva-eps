

<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Informeproduccion.ascx.cs" Inherits="controls_Informeproduccion" %>
    <%@ Register src="Message.ascx" tagname="Message" tagprefix="uc1" %>

    <%@ Register src="MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc2" %>

    <uc1:Message ID="Message1" runat="server" />
    <uc2:MessageAlert ID="MessageAlert1" runat="server" />
    <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-6">
              
              <h1>INFORME DE PRODUCCIÓN</h1>              
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>

    <div class="card card-danger card-outline">
        <div class="card-header">
            <h3 class="card-title"> <i class="fas fa-edit"></i> Consultar Producción</h3>
            <div class="card-tools">
                <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                    <i class="fas fa-minus"></i>
                </button>
            </div>
        </div>


        <div class="card-body">
            <div class="row">
                <div class="col-md-2 col-lg-2">
                    <label class="control-label labelNew">F. Radicación Inicial</label>                    
                    <div class="input-group">
                        <div class="input-group-prepend">
                            <span class="input-group-text">
                                <i class="far fa-calendar-alt"></i>
                            </span>
                        </div>
                        <asp:TextBox ID="txtRadicacionIni" runat="server" CssClass="form-control" MaxLength="10"  Autocomplete="off" onpaste="return false"  onkeypress="BloquearControl();" ></asp:TextBox>
                    </div>
                    <asp:RegularExpressionValidator ID="DateValidator" ControlToValidate="txtRadicacionIni" ToolTip="Fecha Incorrecta"
                        Display="Dynamic" EnableClientScript="true" runat="server"
                         ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                        SetFocusOnError="true" CssClass="input-sm text-red"> * </asp:RegularExpressionValidator>
                </div>
                <div class="col-md-2 col-lg-2">
                    <label class="control-label labelNew">F. Radicación Final</label>                    
                    <div class="input-group">
                        <div class="input-group-prepend">
                            <span class="input-group-text">
                                <i class="far fa-calendar-alt"></i>
                            </span>
                        </div>
                        <asp:TextBox ID="txtRadicacionFin" runat="server" CssClass="form-control" MaxLength="10" Autocomplete="off" onpaste="return false"></asp:TextBox>
                    </div>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="txtRadicacionFin" ToolTip="Fecha Incorrecta"
                        Display="Dynamic" EnableClientScript="true" runat="server"
                         ValidationExpression="^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$"
                        SetFocusOnError="true" CssClass="input-sm text-red"> * </asp:RegularExpressionValidator>
                </div>
                <div class="col-md-2 col-lg-2" runat="server" id="rTipoSolicitud" visible ="false">
                    <div class="form-group">
                        <label class="control-label">Tipo Solicitud</label>
                        <asp:DropDownList ID="drpTipoSolicitud" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Captura" Value="1"></asp:ListItem>                           
                            <asp:ListItem Text="Validador" Value="3"></asp:ListItem>    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-red" ValidationGroup="consulta"
                        ErrorMessage="Tipo solicitud vacia" InitialValue="-1" ControlToValidate="drpTipoSolicitud"></asp:RequiredFieldValidator>
                    </div>
                </div>
                
                
                <div class="col-md-3 col-lg-3">
                    <br />
                    
                </div>
            </div>
        </div>
        <div class="card-footer">
            
                <asp:Button ID="btnConsultar" runat="server" Text="Consultar"
                        ValidationGroup="consulta" CssClass="btn btn-info" OnClick="btnConsultar_Click"   />
          
        </div>
    </div>


    <div class="card card-info card-outline">
        <div class="card-header">
            <h3 class="card-title">
                <i class="fas fa-edit"></i>Detalle Consultado</h3>
            <asp:Label ID="lblCantidad" runat="server" Text="" CssClass="badge badge-warning"></asp:Label>
            <div class=" card-tools pull-right">
               <%-- <asp:DropDownList ID="drpFiltro" runat="server" CssClass="text text-sm">
                    <asp:ListItem Text="CSV" Value=".csv" Selected="True"></asp:ListItem>
                     <asp:ListItem Text="EXCEL" Value=".xlsx"></asp:ListItem>
                </asp:DropDownList>--%>
                <asp:Button ID="btnDescargar" runat="server" Text="Descargar" CausesValidation="false" CssClass="btn btn-danger btn-sm" OnClick="btnDescargar_Click"  />
            </div>            
        </div>

        <div class="card-body">            
            <div class="row" id="rCaptura" runat="server" visible ="false">
                <div class="col-md-12 col-lg-12">
                    <asp:GridView ID="grDetalleProduccionCaptura" runat="server" GridLines="None"
                        Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="10" AllowPaging="True"
                        AutoGenerateColumns="False" OnPageIndexChanging="grDetalleProduccionCaptura_PageIndexChanging" >
                        <Columns>  
                           <asp:BoundField DataField="IdProduccion" HeaderText="IdProduccion" />
                            <asp:BoundField DataField="NoFormulario" HeaderText="No.Formulario" />
                            <asp:BoundField DataField="CantidadCotizante" HeaderText="No.Cotizantes" />                   
                            <asp:BoundField DataField="CantidadBenef" HeaderText="No.Beneficiarios" />
                            <asp:BoundField DataField="FechaEjecucion" HeaderText="Fecha Ejecución" />
                            <asp:BoundField DataField="TipoCaptura" HeaderText="Tipo Captura" />

                        </Columns>
                        <HeaderStyle CssClass="bg-dark" />
                    </asp:GridView>
                </div>
            </div>

            <div class="row" id="rValidador" runat="server" visible ="false">
                <div class="col-md-12 col-lg-12">
                    <asp:GridView ID="grdDetalleValidador" runat="server" GridLines="None"
                        Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="10" AllowPaging="True"
                        AutoGenerateColumns="False" OnPageIndexChanging="grdDetalleValidador_PageIndexChanging" >
                        <Columns>  
                           <asp:BoundField DataField="IdProduccion" HeaderText="IdProduccion" />
                            <asp:BoundField DataField="NoFormulario" HeaderText="No.Formulario" />
                            <asp:BoundField DataField="CantidadCotizante" HeaderText="No.Cotizantes" />                   
                            <asp:BoundField DataField="FechaEjecucion" HeaderText="Fecha Ejecución" />

                        </Columns>
                        <HeaderStyle CssClass="bg-dark" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>