<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="mobility.aspx.cs" Inherits="master_Default" %>

<%@ Register src="../controls/Message.ascx" tagname="Message" tagprefix="uc1" %>
<%@ Register src="../controls/MessageAlert.ascx" tagname="MessageAlert" tagprefix="uc2" %>

<%@ Register src="../controls/FiltroXTipoSolicitud.ascx" tagname="FiltroXTipoSolicitud" tagprefix="uc3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-6">
            <h1>PreRadicación: <b> MOVILIDAD </b></h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>

    <uc1:Message ID="Message1" runat="server" />
    <uc2:MessageAlert ID="MessageAlert1" runat="server" />

    <div class="card card-info  card-outline">
        <div class="card-header">
            <h3 class="card-title">
            <i class="fas fa-edit"></i>
                Datos de Ingreso</h3>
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
                        <label class="control-label"> Tipo documento</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpTipoDocumento" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Tipo Documento vacio" ControlToValidate="drpTipoDocumento" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                 <div class="col-md-2 col-lg-2">
                    <label class="control-label"> No.Documento </label><span class="text-red">*</span>
                    <asp:TextBox ID="txtNoDocumento" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumento" ></asp:RequiredFieldValidator>
                </div>

                <div class="col-md-4 col-lg-4">
                    <div class="form-group">
                        <label class="control-label"> Dirección</label><span class="text-red">*</span>
                        <asp:TextBox ID="txtLuis" runat="server" CssClass="form-control text-bold text-blue" AutoComplete="off" onpaste="return false;" oncopy="return false;" onkeypress="Direccion();"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" CssClass="text-red text-xs" Display="Dynamic" ToolTip="Campo requerido" ValidationGroup="Registro"
                            ErrorMessage="Dirección vacia" ControlToValidate="txtLuis"></asp:RequiredFieldValidator>          
                    </div>
                </div>

                <div class="col-md-2 col-lg-2">
                    <label class="control-label"> Teléfono fijo </label>
                    <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" AutoComplete="off" MaxLength="10" onkeypress="ValorNum();" onpaste="return false;" oncopy="return false;"></asp:TextBox>                    
     
                </div>

                <div class="col-md-2 col-lg-2">
                    <label class="control-label"> Celular </label><span class="text-red">*</span>
                    <asp:TextBox ID="txtCelular" runat="server" CssClass="form-control" AutoComplete="off" MaxLength="10" onkeypress="ValorNum();" onpaste="return false;" oncopy="return false;"></asp:TextBox>                    
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Teléfono vacio" ControlToValidate="txtCelular" ></asp:RequiredFieldValidator>
                </div>        
            </div>
            <div class="row">   
                <div class="col-md-3 col-lg-3">
                    <label class="control-label"> Correo </label>                    
                    <div class="input-group">
                        <div class="input-group-prepend">
                          <span class="input-group-text">
                            <i class="far fa-envelope fa-fw"></i>
                          </span>
                        </div>
                            <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" AutoComplete="off" placeholder="name@correo.com" onpaste="return false;" oncopy="return false;"></asp:TextBox>
                    </div>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ToolTip="Formato correo invalido"
                            ControlToValidate="txtCorreo" Display="Dynamic" ErrorMessage="Correo invalido" 
                            SetFocusOnError="True" CssClass="text-red text-xs"
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" > </asp:RegularExpressionValidator>
                </div>                  
                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> Departamento</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpDepartamento" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpDepartamento_SelectedIndexChanged" >                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Departamento vacio" ControlToValidate="drpDepartamento" ></asp:RequiredFieldValidator>
                    </div>
                </div> 
                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> Municipio</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpMunicipio" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Municipio vacio" ControlToValidate="drpMunicipio" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> Tipo Encuesta SISBEN</label>
                        <asp:DropDownList ID="drpEncuestaSISBEN" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                    </div>
                </div>
             </div>
             <div class="row">
                 <div class="col-md-10 col-lg-10">
                    <div class="form-group">
                        <label class="control-label"> Poblacion Especial</label>
                        <asp:DropDownList ID="drpPoblacionEsp" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                    </div>
                </div>
                
                 <div class="col-md-2 col-lg-2">
                    <label class="control-label"> Cantidad Benef. </label>                    
                    <asp:TextBox ID="txtCantBeneficiarios" runat="server" CssClass="form-control" AutoComplete="off" onkeypress="ValorNum();"></asp:TextBox>
                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Cantidad vacio" ControlToValidate="txtCantBeneficiarios" ></asp:RequiredFieldValidator>--%>
                </div>

                <%--<div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> Sub.Categoría SISBEN</label>
                        <asp:DropDownList ID="drpSubCatSISBEN" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                    </div>
                </div> --%>
             </div>
            <div class="row">
                <div class="col-lg-6">
                    <div class="card card-dark card-outline">
                        <div class="card-header">
                            <h3 class="card-title">
                            <i class="fas fa-book"></i> Agregar Beneficiarios</h3>
                            <%--<div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                                    <i class="fas fa-minus"></i>
                                </button>
                            </div>--%>
                        </div>
                        <div class="card-body">
                            <div class="row">
                            
                                    <div class="col-md-4 col-lg-4">
                                        <div class="form-group">
                                            <label class="control-label"> Tipo Docu. Benf.</label>
                                            <asp:DropDownList ID="drpTipoDocBeneficiario" runat="server" CssClass="form-control">                                    
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef" InitialValue="-1"
                                                ErrorMessage="Tipo No. Documento vacio" ControlToValidate="drpTipoDocBeneficiario" ></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                     <div class="col-md-4 col-lg-4">
                                        <label class="control-label"> No.Docu. Benef. </label>
                                        <asp:TextBox ID="txtNoDocumentoBenef" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef"
                                                ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumentoBenef" ></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-4 col-lg-4">
                                        <div class="form-group">
                                            <label class="control-label"> Parentesco.</label>
                                            <asp:DropDownList ID="drpParentesco" runat="server" CssClass="form-control">                                    
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Benef"
                                                ErrorMessage="Parentesco vacio" InitialValue="-1" ControlToValidate="drpParentesco" ></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                           
                            </div>
                        </div>
                        <div class="card-footer">
                            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" 
                                ValidationGroup="Benef" CssClass="btn btn-dark btn-sm" OnClick="btnAgregar_Click" />
                        </div>
                    </div>
                </div>
                 <div class="col-lg-6">

                    <asp:GridView ID="grBeneficiarios" runat="server" GridLines="None"
                        Width="100%" CssClass="table table-bordered table-hover table-responsive-sm table-sm" PageSize="15" AllowPaging="True" 
                            AutoGenerateColumns="False" OnRowCommand="grBeneficiarios_RowCommand" OnRowCreated="grBeneficiarios_RowCreated">
                        <Columns>
                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-primary btn-block btn-sm"
                                        CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" OnClientClick="return confirm('Desea Eliminar el registro?')" CommandName="Eliminar"/>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="IdTipoIdentificacion" HeaderText="IdTipoIdentificacion" />
                            <asp:BoundField DataField="TipoIdentificacion" HeaderText="TipoIdentificacion" />
                            <asp:BoundField DataField="NumeroIdentificacion" HeaderText="NumeroIdentificacion" />
                            <asp:BoundField DataField="IdParentesco" HeaderText="IdParentesco" />
                            <asp:BoundField DataField="Parentesco" HeaderText="Parentesco" />                            
                        </Columns>
                        <HeaderStyle CssClass="bg-dark" />
                    </asp:GridView>
                </div>
            </div>
             <div class="row">
                <div class="col-md-12 col-lg-12"> 
                    <div class="form-group">
                        <label class="control-label">Seleccionar archivo</label>
                        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" />
                        <h5><small class="Sub-heading">Cargar Formulario y anexos en un archivo PDF (.pdf)</small></h5>
                    </div>
                </div>
            </div>
        </div>
        <div class="card-footer">
            <button type="button" class="btn btn-primary btn-block" data-toggle="modal" data-target="#myModal">REGISTRAR DATOS</button>
            <%--<asp:Button ID="btnRegistrar" runat="server" Text="Registrar" 
                ValidationGroup="Registro" CssClass="btn btn-success" OnClick="btnRegistrar_Click"/>--%>
        </div>
    </div>
    <uc3:FiltroXTipoSolicitud ID="FiltroXTipoSolicitud1" runat="server" />

    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" data-backdrop="static" aria-labelledby="myModalLabel"
        aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <%--<button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>--%>
                    <h2 class="modal-title text-bold" id="myModalLabel">
                      Confirmar Registro</h2>                      
                </div>
                <div class="modal-body">                    
                       <%-- <div class="col-md-2 col-lg-2">--%>
                        <div class="form-group">
                            <label class="control-label"> Tipo documento</label><span class="text-red"> *</span>
                            <asp:DropDownList ID="drpTipoDocumentoConf" runat="server" CssClass="form-control">                                    
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" Display="Dynamic" InitialValue="-1" ValidationGroup="Registro" CssClass="text-red text-xs" 
                                ErrorMessage="Tipo Documento vacio" ControlToValidate="drpTipoDocumentoConf" ></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="CompareValidator1" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Tipo Doc. diferentes" ControlToCompare="drpTipoDocumento" ControlToValidate="drpTipoDocumentoConf"></asp:CompareValidator>
                        </div>
                       <div class="form-group">
                            <label class="control-label"> No.Documento </label><span class="text-red">*</span>
                            <asp:TextBox ID="txtNoDocumentoConf" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" Display="Dynamic" ValidationGroup="Registro" CssClass="text-red text-xs" 
                                    ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumentoConf" ></asp:RequiredFieldValidator>
                           <asp:CompareValidator ID="CompareValidator2" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Documentos diferentes" ControlToCompare="txtNoDocumento" ControlToValidate="txtNoDocumentoConf"></asp:CompareValidator>
                        </div>
                    
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cerrar</button>
                    <asp:Button ID="btnRegistrar" runat="server" Text="CONFIRMAR DATOS" 
                        ValidationGroup="Registro" CssClass="btn btn-success" OnClick="btnRegistrar_Click"/>
                    <%--asp:Button ID="Button1" runat="server" Text="CONFIRMAR DATOS" 
                            ValidationGroup="Registro" CssClass="btn btn-success" OnClick="btnRegistrar_Click" />  --%>                                
                </div>
            </div>
        </div>
   </div>
</asp:Content>

