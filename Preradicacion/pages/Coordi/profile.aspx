<%@ Page Title="" Language="C#" MasterPageFile="~/master/MasterCoordinador.master" AutoEventWireup="true" CodeFile="profile.aspx.cs" Inherits="master_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-6">
            <h1>Perfil</b></h1>
          </div>
        </div>
      </div><!-- /.container-fluid -->
    </section>
    <div class="row">
        <div class="col-md-3">

            <!-- Profile Image -->
            <div class="card card-primary card-outline">
                <div class="card-body box-profile">
                    <div class="text-center">
                        <img class="profile-user-img img-fluid img-circle" src="<%=Page.ResolveUrl("~/dist/img/images2.jpg")%>" alt="Perfil">
                    </div>

                    <h3 class="profile-username text-center">
                        <asp:Label ID="lblUser" runat="server" Text=""></asp:Label></h3>

                    <p class="text-muted text-center">
                        <asp:Label ID="lblCargo" runat="server" Text="Comercial"></asp:Label>
                    </p>

                    <ul class="list-group list-group-unbordered mb-3">
                        <li class="list-group-item">
                            <b>SAT</b> <a class="float-right">0</a>
                        </li>
                        <li class="list-group-item">
                            <b>Afiliación</b> <a class="float-right">0</a>
                        </li>
                        <li class="list-group-item">
                            <b>Inclusión</b> <a class="float-right">0</a>
                        </li>
                        <li class="list-group-item">
                            <b>Movilidad</b> <a class="float-right">0</a>
                        </li>
                        <li class="list-group-item">
                            <b>Reingresos</b> <a class="float-right">0</a>
                        </li>
                        <li class="list-group-item">
                            <b>Crear Empresa</b> <a class="float-right">0</a>
                        </li>
                    </ul>

                    <a href="#" class="btn btn-primary btn-block"><b>Ver Detalles</b></a>
                </div>
                <!-- /.card-body -->
            </div>
            <!-- /.card -->


            <!-- /.card -->
        </div>
        <!-- /.col -->
        <div class="col-md-9">
            <div class="card card-blue  card-outline">
                <div class="card-header">
                    <h3 class="card-title">
                        <i class="fas fa-edit"></i>
                        Editar Información</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse">
                            <i class="fas fa-minus"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <form class="form-horizontal">
                        <div class="form-group row">
                            <label for="inputName" class="col-sm-2 col-form-label">Nombre</label>
                            <div class="col-sm-10">
                                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                    ErrorMessage="*" ControlToValidate="txtNombre"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="form-group row">
                            <label for="inputEmail" class="col-sm-2 col-form-label">Email</label>
                            <div class="col-sm-10">
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                    ErrorMessage="*" ControlToValidate="txtEmail"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="form-group row">
                            <label for="inputName2" class="col-sm-2 col-form-label">Celular</label>
                            <div class="col-sm-10">
                                <asp:TextBox ID="txtCelular" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                    ErrorMessage="*" ControlToValidate="txtCelular"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <hr />
                        <h4>Cambiar Contraseña</h4>
                        <hr />
                        <div class="form-group row">
                            <label for="inputName2" class="col-sm-2 col-form-label">Contraseña Actual</label>
                            <div class="col-sm-10">
                                <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" AutoComplete="off" TextMode="Password" ></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                    ErrorMessage="*" ControlToValidate="txtCelular"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="form-group row">
                            <label for="inputName2" class="col-sm-2 col-form-label">Nueva Contraseña</label>
                            <div class="col-sm-10">
                                <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control" AutoComplete="off" TextMode="Password"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                    ErrorMessage="*" ControlToValidate="txtCelular"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="form-group row">
                            <label for="inputName2" class="col-sm-2 col-form-label">Confirmar Contraseña</label>
                            <div class="col-sm-10">
                                <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control" AutoComplete="off" TextMode="Password"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="Registro"
                                    ErrorMessage="*" ControlToValidate="txtCelular"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <%--<div class="form-group row">
                    <label for="inputExperience" class="col-sm-2 col-form-label">Experience</label>
                    <div class="col-sm-10">
                        <textarea class="form-control" id="inputExperience" placeholder="Experience"></textarea>
                    </div>
                    </div>
                    <div class="form-group row">
                    <label for="inputSkills" class="col-sm-2 col-form-label">Skills</label>
                    <div class="col-sm-10">
                        <input type="text" class="form-control" id="inputSkills" placeholder="Skills">
                    </div>
                    </div>--%>

                        <div class="form-group row">
                            <div class="offset-sm-2 col-sm-10">
                                <asp:Button ID="btnRegistrar" runat="server" Text="Actualizar"
                                    ValidationGroup="Registro" CssClass="btn btn-danger" />
                            </div>
                        </div>
                    </form>
                </div>
                <!-- /.card -->
            </div>
            <!-- /.col -->
        </div>
    </div>
</asp:Content>

