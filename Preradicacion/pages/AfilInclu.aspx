<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterPage.master" AutoEventWireup="true" CodeFile="AfilInclu.aspx.cs" Inherits="master_Default" %>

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
            <h1>PreRadicación: <asp:Label ID="lblTitle" runat="server" Text="" Font-Bold="true"></asp:Label> </h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>

    <uc1:Message ID="Message1" runat="server" />
    <uc2:MessageAlert ID="MessageAlert1" runat="server" />

    <div class="card card-secondary card-outline">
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
                 <div class="col-md-2 col-lg-2" id="tTipoAfiliacin" runat="server">
                    <div class="form-group">
                        <label class="control-label"> Tipo afiliación</label><span class="text-red"> *</span>
                        <asp:DropDownList ID="drpTipoAfiliacion" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpTipoAfiliacion_SelectedIndexChanged">    
                            <asp:ListItem Text="Afiliación subsidiada" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Afiliación Constributiva solidaria" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Tipo afiliación" ControlToValidate="drpTipoAfiliacion" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                 <div class="col-md-2 col-lg-2">
                    <div class="form-group">
                        <label class="control-label"> Tipo documento</label><span class="text-red"> *</span>
                        <asp:DropDownList ID="drpTipoDocumento" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Tipo Documento vacio" ControlToValidate="drpTipoDocumento" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                 <div class="col-md-2 col-lg-2">
                    <label class="control-label"> No.Documento </label><span class="text-red">*</span>
                    <asp:TextBox ID="txtNoDocumento" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumento" ></asp:RequiredFieldValidator>
                </div>

                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> Departamento</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpDepartamento" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpDepartamento_SelectedIndexChanged" AutoPostBack="true">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Departamento vacio" ControlToValidate="drpDepartamento" ></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label"> Municipio</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpMunicipio" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpMunicipio_SelectedIndexChanged">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Municipio vacio" ControlToValidate="drpMunicipio" ></asp:RequiredFieldValidator>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-6 col-lg-6">
                    <div class="form-group">
                        <label class="control-label"> IPS</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpIps" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                            ErrorMessage="Ips vacio" ControlToValidate="drpIps" ></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-2 col-lg-2">
                    <label class="control-label"> Cantidad Benef. </label>                    
                    <asp:TextBox ID="txtCantBeneficiarios" runat="server" CssClass="form-control" AutoComplete="off" onkeypress="ValorNum();"></asp:TextBox>
                    <%--asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Cantidad vacio" ControlToValidate="txtCantBeneficiarios" ></asp:RequiredFieldValidator>--%>
                </div>   
                
                <div class="col-md-2 col-lg-2" id="tDocEmpleador" runat="server">
                    <div class="form-group">
                        <label class="control-label"> Tipo Doc. Empleador</label><span class="text-red">*</span>
                        <asp:DropDownList ID="drpTpoDocEmpleador" runat="server" CssClass="form-control">                                    
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" InitialValue="-1" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="Tipo Documento empleador vacio" ControlToValidate="drpTpoDocEmpleador" ></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="col-md-2 col-lg-2" id="NDocEmpleador" runat="server">
                    <label class="control-label"> No.Doc. Empleador </label><span class="text-red">*</span>
                    <asp:TextBox ID="txtDocEmpleador" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                            ErrorMessage="No. Documento empleador vacio." ControlToValidate="txtDocEmpleador" ></asp:RequiredFieldValidator>
                </div>   
            </div>

            <div class="row"  id="tPoblacionEspecial" runat="server" visible="false">
                <div class="col-md-9 col-lg-9">
                    <div class="form-group">
                        <label class="control-label labelNew">Poblacion Especial</label>
                        <asp:DropDownList ID="drpPoblacionEsp" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpPoblacionEsp_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                </div>   
                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label labelNew">Tipo Encuesta SISBEN</label>
                        <asp:DropDownList ID="drpEncuestaSISBEN" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpEncuestaSISBEN_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-3 col-lg-3">
                    <div class="form-group">
                        <label class="control-label labelNew">Excepcion de traslado</label>
                        <asp:DropDownList ID="drpExcepcionTraslado" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpExcepcionTraslado_SelectedIndexChanged">
                             <asp:ListItem Text="Si" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>   
                <div class="col-md-9 col-lg-9">
                    <div class="form-group">
                        <label class="control-label labelNew">Causal Excepción</label>
                        <asp:DropDownList ID="drpCausalExcepcion" runat="server" CssClass="form-control" Enabled="false">
                            <asp:ListItem Text="Unificación del grupo familiar" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Cobertura Geografica" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
            </div>
             <div class="row">
                <div class="col-md-12 col-lg-12"> 
                    <div class="form-group">
                        <label class="control-label">Seleccionar archivo</label><span class="text-red">*</span>
                        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" />
                        <h5><small class="Sub-heading">Cargar Formulario y anexos en un archivo PDF (.pdf)</small></h5>
                    </div>
                </div>
            </div>
        </div>
        <div class="card-footer">            
            <button type="button" class="btn btn-primary btn-block" data-toggle="modal" data-target="#myModal">REGISTRAR DATOS</button>
             <%--<asp:Button ID="Button1" runat="server" Text="pruebas" data-toggle="modal" data-target="#myModal"
                        ValidationGroup="Registro" CssClass="btn btn-dark" />--%>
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
                     <%-- <br />
                      <asp:Label ID="lbl1" runat="server" CssClass="text-bold text-green" ></asp:Label><br />
                      <asp:Label ID="lbl2" runat="server" CssClass="text-bold text-orange" ></asp:Label>--%>
                </div>
                <div class="modal-body">                    
                       <%-- <div class="col-md-2 col-lg-2">--%>
                        <div class="form-group">
                            <label class="control-label"> Tipo documento</label><span class="text-red"> *</span>
                            <asp:DropDownList ID="drpTipoDocumentoConf" runat="server" CssClass="form-control">                                    
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" Display="Dynamic" InitialValue="-1" ValidationGroup="Registro" CssClass="text-red text-xs" 
                                ErrorMessage="Tipo Documento vacio" ControlToValidate="drpTipoDocumentoConf" ></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="CompareValidator1" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Tipo Doc. diferentes" ControlToCompare="drpTipoDocumento" ControlToValidate="drpTipoDocumentoConf"></asp:CompareValidator>
                        </div>
                       <div class="form-group">
                            <label class="control-label"> No.Documento </label><span class="text-red">*</span>
                            <asp:TextBox ID="txtNoDocumentoConf" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" ValidationGroup="Registro" CssClass="text-red text-xs" 
                                    ErrorMessage="No. Documento vacio" ControlToValidate="txtNoDocumentoConf" ></asp:RequiredFieldValidator>
                           <asp:CompareValidator ID="CompareValidator2" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Documentos diferentes" ControlToCompare="txtNoDocumento" ControlToValidate="txtNoDocumentoConf"></asp:CompareValidator>
                        </div>
                       
                    
                        <div class="form-group" id="tDocEmpleadorConf" runat="server">
                            <label class="control-label"> Tipo Doc. Empleador</label><span class="text-red">*</span>
                            <asp:DropDownList ID="drpTipoDocEmpleadorConf" runat="server" CssClass="form-control">                                    
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" ValidationGroup="Registro" InitialValue="-1" CssClass="text-red text-xs"
                                ErrorMessage="Tipo Documento empleador vacio" ControlToValidate="drpTipoDocEmpleadorConf" ></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="CompareValidator3" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Tipo Doc.Emp diferentes" ControlToCompare="drpTpoDocEmpleador" ControlToValidate="drpTipoDocEmpleadorConf"></asp:CompareValidator>
                        </div>
                    

                    <div class="form-group" id="NDocEmpleadorConf" runat="server">
                        <label class="control-label"> No.Doc. Empleador </label><span class="text-red">*</span>
                        <asp:TextBox ID="txtDocumentoEmpConf" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" ValidationGroup="Registro" CssClass="text-red text-xs"
                                ErrorMessage="No. Documento empleador vacio." ControlToValidate="txtDocumentoEmpConf" ></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator4" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                ErrorMessage="Documentos Emp. diferentes" ControlToCompare="txtDocEmpleador" ControlToValidate="txtDocumentoEmpConf"></asp:CompareValidator>
                    </div>
             
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cerrar</button>
                    <asp:Button ID="btnRegistrar" runat="server" Text="CONFIRMAR DATOS" 
                        ValidationGroup="Registro" CssClass="btn btn-dark" OnClick="btnRegistrar_Click" />                    
                </div>
            </div>
        </div>
   </div>

</asp:Content>

