<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterTipificacion.master" AutoEventWireup="true" CodeFile="typing.aspx.cs" Inherits="master_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .padding {
            padding-right: 1px !important;
            padding-left: 1px !important;
        }

        .padding-right {
            padding-right: 1px !important;
            padding-left: 1px !important;
        }

        .labelNew {
            font-size: 12px !important;
            margin-top: 5px !important;
        }

        .input-sm {
            font-size: 12px !important;
        }

        .cardbody {
            padding-top: 2px !important;
            padding-bottom: 10px !important;
        }

        .cardnew {
            margin-bottom: 8px !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
        <ContentTemplate>
            <div class="row">
                <div class="col-lg-7 padding-right">
                    <div class="">
                        <asp:Literal ID="ltTable" runat="server" />
                    </div>
                </div>
                <div class="col-lg-5 padding">
                    <div class="row">
                        <div class="col-md-5 col-lg-5">
                            <b class="text-sm">FORMULARIO: </b>
                            <asp:Label ID="lblFormulario" runat="server" Text="" CssClass="text text-info text-bold"></asp:Label>
                        </div>
                        <div class="col-md-4 col-lg-4">
                            <b class="text-sm">REGIMEN: </b>
                            <asp:Label ID="lblRegimen" runat="server" Text="" CssClass="text text-info text-bold"></asp:Label>
                        </div>
                        <div class="col-md-3 col-lg-3 float-right">
                            <asp:Button ID="btnAtrasPdf" runat="server" Text="<" CausesValidation="false"
                                CssClass="btn btn-default btn-sm" ToolTip="Atras" OnClick="btnAtrasPdf_Click" />
                            pág
                            <asp:Label ID="lblPag" runat="server" Text="1/7" CssClass="text-dark text-bold text-sm"></asp:Label>
                            <asp:Button ID="btnSiguientePdf" runat="server" Text=">" CausesValidation="false"
                                CssClass="btn btn-default btn-sm" ToolTip="Siguiente" OnClick="btnSiguientePdf_Click" />
                        </div>
                    </div>


                    <div class="card card-primary card-outline cardnew">
                        <div class="card-header">
                            <h3 class="card-title text-sm">
                                <i class="fas fa-edit"></i>Tipificación</h3>
                        </div>
                        <div class="card-body cardbody">
                            <div class="row">
                                <div class="col-md-2 col-lg-2">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Código</label>
                                        <asp:TextBox ID="txtTipoDocumental" runat="server" CssClass="form-control" AutoComplete="Off" AutoPostBack="true" onkeypress="ValorNum();" OnTextChanged="txtTipoDocumental_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator37" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Guardar"
                                            ErrorMessage="Código vacio" ControlToValidate="txtTipoDocumental"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-10 col-lg-10">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">Tipo documental</label>
                                        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" AutoComplete="Off"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Guardar"
                                            ErrorMessage="Nombre vacio" ControlToValidate="txtNombre"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12 col-lg-12">
                                    <div class="text-sm input-group-sm">
                                        <label class="control-label labelNew">GF</label>
                                        <asp:DropDownList ID="drpGF" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro" InitialValue="-1"
                                            ErrorMessage="Tipo vacio" ControlToValidate="drpGF"></asp:RequiredFieldValidator>
                                    </div>
                                </div>

                            </div>

                        </div>
                        <div class="card-footer">
                            <asp:Label ID="lblMensaje" runat="server" Text="" CssClass="text-sm text-danger text-bold text-uppercase"></asp:Label>
                            <asp:Button ID="btnAceptar" runat="server" Text="GUARDAR" CssClass="btn btn-flat btn-dark btn-sm btn-block" OnClick="btnAceptar_Click" ValidationGroup="Guardar" />
                        </div>
                    </div>
                    <br />
                    <br />
                    <a href="Ask.aspx">
                        <button type="button" class="btn btn-danger btn-block btn-flat btn-sm"><i class="fas fa-times-circle"></i>Inicio</button>
                    </a>
                    <br />
                    <br />
                    <%-- <div class="row">--%>

                    <asp:Panel ID="pnlResultado" runat="server" Visible="false">

                        <div class="row">
                            <div class="col-md-12 col-lg-12">

                                <div class="card card-warning card-outline cardnew">
                                    <div class="card-header">
                                        <h3 class="card-title text-sm">
                                            <i class="fas fa-edit"></i>TIPOS DOCUMENTALES <b>FALTANTES</b></h3>
                                    </div>
                                    <div class="card-body cardbody">
                                        <div class="row">
                                            <div class="col-md-12 col-lg-12">
                                                <asp:GridView ID="grFaltantes" runat="server" GridLines="None"
                                                    Width="100%" CssClass="table table-bordered table-hover table-responsive-sm text-sm table-sm" PageSize="10" AllowPaging="True"
                                                    AutoGenerateColumns="False">
                                                    <Columns>
                                                        <asp:BoundField DataField="CodigoTipoDocumental" HeaderText="Tipo Documental" />
                                                        <asp:BoundField DataField="TipoDocumental" HeaderText="Nombre Tipo Documental" />
                                                        <asp:BoundField DataField="NoDocumento" HeaderText="No.Documento" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="bg-dark text-sm" />
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="card-footer">
                                        <%--<asp:Label ID="Label1" runat="server" Text="" CssClass="text-sm text-danger text-bold text-uppercase"></asp:Label>--%>
                                        <asp:Button ID="btnProcesar" runat="server" Text="PROCESAR" CssClass="btn btn-flat btn-info btn-sm btn-block" OnClientClick="return confirm('¿Realmente desea crear los Tipos Documentales?')" ValidationGroup="Guardar" OnClick="btnProcesar_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                    <%-- </div>--%>
                    <%-- </div>--%>
                </div>
            </div>


        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="txtTipoDocumental" />

        </Triggers>
    </asp:UpdatePanel>


</asp:Content>

