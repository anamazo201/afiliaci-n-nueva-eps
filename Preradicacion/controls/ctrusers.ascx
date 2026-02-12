<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ctrusers.ascx.cs" Inherits="controls_ctrusers" %>
<%@ Register Src="../controls/Message.ascx" TagName="Message" TagPrefix="uc1" %>
<%@ Register Src="../controls/MessageAlert.ascx" TagName="MessageAlert" TagPrefix="uc2" %>


<section class="content-header">
        <div class="container-fluid">
            <div class="row mb-2">
                <div class="col-sm-6">
                    <h1>Administración de usuarios</h1>
                </div>
            </div>
        </div>
        <!-- /.container-fluid -->
    </section>

    <uc1:Message ID="Message1" runat="server" />
    <uc2:MessageAlert ID="MessageAlert1" runat="server" />



    <div class="row">
        <div class="col-md-3">
            <asp:Button ID="btnNuevoRegistro" runat="server" Text="Nuevo Usuario" CausesValidation="false" CssClass="btn btn-primary btn-block mb-3" OnClick="btnNuevoRegistro_Click" />

            <div class="card">
                <div class="card-header">
                    <h3 class="card-title">Eventos</h3>

                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="collapse">
                            <i class="fas fa-minus"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body p-0" style="display: block;">
                    <ul class="nav nav-pills flex-column">
                        <li class="nav-item">
                            <a href="User.aspx" class="nav-link">
                                <i class="far fa-user"></i>Usuarios
                                 <span class="badge bg-gradient-success float-right">
                                    <asp:Label ID="lblCantidad" runat="server" Text=""></asp:Label>
                                 </span>
                            </a>
                        </li>
                        <%--<li class="nav-item active">
                            <a href="#" class="nav-link" data-toggle="modal" data-target="#myModal">
                                <i class="fas fa-user-clock"></i> Rol
                                <span class="badge bg-primary float-right">5300</span>
                            </a>
                        </li>
                        <li class="nav-item">
                            <a href="#" class="nav-link">
                                <i class="far fa-envelope"></i>Sent
                            </a>
                        </li>
                        <li class="nav-item">
                            <a href="#" class="nav-link">
                                <i class="far fa-file-alt"></i>Drafts
                            </a>
                        </li>
                        <li class="nav-item">
                            <a href="#" class="nav-link">
                                <i class="fas fa-filter"></i>Junk
                    <span class="badge bg-warning float-right">65</span>
                            </a>
                        </li>
                        <li class="nav-item">
                            <a href="#" class="nav-link">
                                <i class="far fa-trash-alt"></i>Trash
                            </a>
                        </li>--%>
                    </ul>
                </div>
                <!-- /.card-body -->
            </div>
            <!-- /.card -->
            <div class="card">
                <div class="card-header">
                    <h3 class="card-title">Estados</h3>

                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="collapse">
                            <i class="fas fa-minus"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body p-0">
                    <ul class="nav nav-pills flex-column">
                        <li class="nav-item">
                            <a href="User.aspx?IdRol=1" class="nav-link">
                                <i class="far fa-circle text-primary"></i>
                                Activo
                            </a>
                        </li>
                        <li class="nav-item">
                            <a href="User.aspx?IdRol=0" class="nav-link">
                                <i class="far fa-circle text-warning"></i>Inactivo
                            </a>
                        </li>
                        <li class="nav-item">
                            <a href="User.aspx?IdRol=2" class="nav-link">
                                <i class="far fa-circle text-danger"></i>
                                Bloqueado
                            </a>
                        </li>
                        
                        
                    </ul>
                </div>
                <!-- /.card-body -->
            </div>
            <!-- /.card -->
        </div>
        <div class="col-md-9">
            <div class="card card-blue card-outline" id="rDatosIngreso" runat="server" visible="false">
                <div class="card-header">
                    <h3 class="card-title">
                        <i class="fas fa-edit"></i>Datos de Ingreso</h3>
                    <div class="card-tools pull-right">
                        <%-- <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                    <i class="fas fa-minus"></i>
                </button>--%>
                        <div id="reinicia" runat="server" visible="false">
                            <button type="button" class="btn btn-danger btn-sm" data-toggle="modal" data-target="#myModal"><i class="fa fa-recycle"></i> Reiniciar Clave</button>
                        </div>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">

                        <div class="col-md-2 col-lg-2 input-group-sm">
                            <label class="control-label">Código asesor</label><span class="text-red">*</span>
                            <asp:TextBox ID="txtCodigoAsesor" runat="server" CssClass="form-control" onpaste="return false;" oncopy="return false;" MaxLength="10" AutoComplete="off"></asp:TextBox>

                            <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Código asesor" ControlToValidate="txtCodigoAsesor"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-2 col-lg-2 input-group-sm">
                            <div class="form-group input-group-sm">
                                <label class="control-label">Tipo Documento</label><span class="text-red">*</span>
                                <asp:DropDownList ID="drpTipoDocumento" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" CssClass="text-red text-xs" InitialValue="-1" ValidationGroup="Registro"
                                    ErrorMessage="Tipo documento vacio" ControlToValidate="drpTipoDocumento"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="col-md-2 col-lg-2 input-group-sm">
                            <label class="control-label">No.Documento</label><span class="text-red">*</span>
                            <asp:TextBox ID="txtNoDocumento" runat="server" CssClass="form-control" AutoComplete="off" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumento"></asp:RequiredFieldValidator>

                        </div>
                        <div class="col-md-4 col-lg-4 input-group-sm">
                            <label class="control-label">Nombre</label><span class="text-red">*</span>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" AutoComplete="off" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Nombre" ControlToValidate="txtNombre"></asp:RequiredFieldValidator>

                        </div>
                        <div class="col-md-2 col-lg-2 input-group-sm">
                            <div class="form-group input-group-sm">
                                <label class="control-label">Estado</label><span class="text-red">*</span>
                                <asp:DropDownList ID="drpEstado" runat="server" CssClass="form-control input-group-sm">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                    ErrorMessage="Estado" ControlToValidate="drpEstado"></asp:RequiredFieldValidator>
                            </div>
                        </div>


                    </div>
                    <div class="row">
                        <div class="col-md-2 col-lg-2">
                            <div class="form-group input-group-sm">
                                <label class="control-label">Rol</label><span class="text-red">*</span>
                                <asp:DropDownList ID="drpRol" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                    ErrorMessage="Rol vacio" ControlToValidate="drpRol"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="col-md-4 col-lg-4">
                            <div class="form-group input-group-sm">
                                <label class="control-label">Cargo</label><span class="text-red">*</span>
                                <asp:DropDownList ID="drpCargo" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                    ErrorMessage="Cargo vacio" ControlToValidate="drpCargo"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="col-md-4 col-lg-4">
                            <label class="control-label">Email </label>
                            <div class="input-group input-group-sm">
                                <div class="input-group-prepend">
                                    <span class="input-group-text">
                                        <i class="far fa-envelope fa-fw"></i>
                                    </span>
                                </div>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" AutoComplete="off" placeholder="name@correo.com" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                            </div>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ToolTip="Formato correo invalido"
                                ControlToValidate="txtEmail" Display="Dynamic" ErrorMessage="Correo invalido"
                                SetFocusOnError="True" CssClass="text-red text-xs"
                                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"> </asp:RegularExpressionValidator>
                        </div>

                        <div class="col-md-2 col-lg-2">
                            <div class="form-group input-group-sm">
                                <label class="control-label">Regimen</label><span class="text-red">*</span>
                                <asp:DropDownList ID="drpRegimen" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Subsidiado" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Contributivo" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                    ErrorMessage="Seleccionar Regimen" ControlToValidate="drpRegimen"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                    </div>
                    <div class="row">
                        <%--<div class="col-md-2 col-lg-2">
                    <label class="control-label"> Celular </label><span class="text-red">*</span>
                    <asp:TextBox ID="txtNoCelular" runat="server" CssClass="form-control" MaxLength="10" AutoComplete="off"></asp:TextBox>

                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                        ErrorMessage="Email" ControlToValidate="txtNoCelular" ></asp:RequiredFieldValidator>
                </div> --%>
                        <div class="col-md-2 col-lg-2">
                            <div class="form-group input-group-sm">
                                <label class="control-label">Regional</label><span class="text-red">*</span>
                                <asp:DropDownList ID="drpRegional" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                    ErrorMessage="Regional vacio" ControlToValidate="drpRegional"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="col-md-2 col-lg-2">
                            <div class="form-group input-group-sm">
                                <label class="control-label">Zonal</label><span class="text-red">*</span>
                                <asp:DropDownList ID="drpZonal" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                                    ErrorMessage="Zonal vacio" ControlToValidate="drpZonal"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="col-md-3 col-lg-3 input-group-sm">
                            <label class="control-label">Oficina base </label>
                            <asp:TextBox ID="txtOficina" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="card-footer">
                    <asp:Button ID="btnRegistrar" runat="server" Text="Aceptar" ValidationGroup="Registro" CssClass="btn btn-success" OnClick="btnRegistrar_Click" />
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CausesValidation="false" CssClass="btn btn-default" OnClick="btnCancelar_Click" />
                </div>
            </div>


            <div class="row">
                <div class="col-md-12">
                    <div class="card card-blue card-outline">
                        <div class="card-header">
                            <h3 class="card-title">
                                <i class="fas fa-edit"></i>Gestión de Usuarios
                                <%--<asp:Label ID="lblCantidad" runat="server" Text="" CssClass="badge bg-warning"></asp:Label>--%>
                            </h3>
                            <div class="card-tools">
                                <div class="input-group input-group-sm" style="width: 350px;">
                                    <%--<input type="text" name="table_search" class="form-control float-right" placeholder="Buscar">--%>
                                    <asp:TextBox ID="txtfind" runat="server" CssClass="form-control float-right" placeholder="Buscar: Código | No.Documento | Nombre " autocomplete="off"></asp:TextBox>

                                    <div class="input-group-append">
                                        <button type="submit" class="btn btn-default" runat="server" id="btnfind" onserverclick="btnfind_Click">
                                            <i class="fas fa-search"></i>
                                        </button>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="card-body table-responsive">
                            <div class="row">
                                <div class="col-md-12 col-lg-12">
                                    <asp:GridView ID="grUsuarios" runat="server" GridLines="None"
                                        Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm text-sm" PageSize="10" AllowPaging="True"
                                        AutoGenerateColumns="False" OnRowCommand="grUsuarios_RowCommand" OnRowCreated="grUsuarios_RowCreated" OnPageIndexChanging="grUsuarios_PageIndexChanging">
                                        <Columns>                                           
                                            <asp:BoundField DataField="CodigoAsesor" HeaderText="Código" />
                                           <%-- <asp:BoundField DataField="TipoDocumento" HeaderText="Tipo Doc." />--%>
                                            <asp:BoundField DataField="DocumentoIdentidad" HeaderText="Documento" />
                                            <asp:BoundField DataField="NombreAsesorComercial" HeaderText="Nombre" />
                                            <%--<asp:BoundField DataField="Cargo" HeaderText="Cargo" />--%>
                                            <asp:BoundField DataField="Rol" HeaderText="Rol" />
                                            <asp:BoundField DataField="NombreRegimen" HeaderText="Regimen" />
                                            <asp:BoundField DataField="Estado" HeaderText="Estado" />
                                            <asp:BoundField DataField="IdAsesor" HeaderText="IdAsesor" />
                                            <asp:BoundField DataField="IdZonal" HeaderText="IdZonal" />
                                            <asp:BoundField DataField="IdCargo" HeaderText="IdCargo" />
                                            <asp:BoundField DataField="IdRegional" HeaderText="IdRegional" />
                                            <asp:BoundField DataField="IdEstado" HeaderText="IdEstado" />
                                            <asp:BoundField DataField="IdRegimen" HeaderText="IdRegimen" />
                                            <asp:BoundField DataField="IdRol" HeaderText="IdRol" />
                                            <asp:BoundField DataField="IdTipoDocumento" HeaderText="IdTipoDocumento" />
                                            <asp:BoundField DataField="Mail" HeaderText="E-mail" />
                                            <asp:BoundField DataField="OficinaBase" HeaderText="OficinaBase" />
                                            <asp:BoundField DataField="FUltimoAcceso" HeaderText="F.Último Acceso" />
                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnEditar" runat="server" Text="Editar" CommandName="Editar" ToolTip="Editar" CssClass="btn btn-xs btn-info" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" />
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="bg-dark" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" data-backdrop="static" aria-labelledby="myModalLabel"
        aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <%--<button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>--%>
                     <h3 class="modal-title text-bold" id="myModalLabel">CONFIRMAR REINICIAR CLAVE</h3>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <h5>¿Desea reiniciar la clave del código asesor:<b> <%= txtCodigoAsesor.Text %> - Rol: <%= drpRol.SelectedItem.Text %> ?</b></h5>                                                
                    </div>

                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnClave" runat="server" Text="Reiniciar Clave" CssClass="btn btn-info" OnClick="btnClave_Click" />
                    <button type="button" class="btn btn-default float-right" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>
