<%@ Page Language="C#" AutoEventWireup="true" CodeFile="remembercode.aspx.cs" Inherits="remembercode" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Recuperar Contraseña NuevaNet | PYS</title>
    <link rel="icon" href="dist/img/favicon.ico" type="image/x-icon" />
    <!-- Google Font: Source Sans Pro -->
    <link rel="stylesheet" href="https://fonts.googleapis.com/css?family=Source+Sans+Pro:300,400,400i,700&display=fallback">
    <!-- Font Awesome -->
    <link rel="stylesheet" href="plugins/fontawesome-free/css/all.min.css">
    <!-- icheck bootstrap -->
    <link rel="stylesheet" href="plugins/icheck-bootstrap/icheck-bootstrap.min.css">
    <!-- Theme style -->
    <link rel="stylesheet" href="dist/css/adminlte.min.css">

    <style type="text/css">
        .html {
            background: url(dist/img/fondo.jpg) no-repeat center center fixed;
            background-size: cover;
            -moz-background-size: cover;
            -webkit-background-size: cover;
            -o-background-size: cover;
        }

        .forgot-icon {
            width: 150px;
            height: 150px;
            object-fit: contain;
            margin-bottom: 1rem;
        }
    </style>
</head>
<body class="hold-transition login-page html">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class="row justify-content-center">
            <div class="login-box">
                <div class="card card-outline">
                    <div class="card-header text-center">
                        <div class="image">
                            <img class="forgot-icon mx-auto d-block" src="dist/img/enviar-por-correo.png" />
                        </div>
                    </div>
                    <div class="card-body">

                        <%--<h4 class="login-box-msg font-weight-bold">Recuperar Contraseña</h4>--%>
                        <h5 class="mb-4 font-weight-bold text-center">¿Olvidaste tu contraseña?</h5>
                        <p class="text-muted mb-4 text-center">Ingresa código de acceso, correo electrónico y te enviaremos un código de 6 dígitos.</p>
                        <div class="row">
                            <div class="col-md-12 col-lg-12">
                                <div class="input-group mb-3">
                                    <div class="input-group-prepend">
                                        <span class="input-group-text bg-white border-right-0">
                                            <i class="fas fa-user"></i>
                                        </span>
                                    </div>
                                    <asp:TextBox ID="txtNoDocumento" runat="server" CssClass="form-control" placeholder="Código asesor" Autocomplete="off"></asp:TextBox>
                                </div>

                                 <div class="input-group mb-3">
                                    <div class="input-group-prepend">
                                        <span class="input-group-text bg-white border-right-0">
                                            <i class="fas fa-user-friends"></i>
                                        </span>
                                    </div>
                                    <asp:DropDownList ID="drpRol" runat="server" CssClass="form-control form-control-user">
                                        <asp:ListItem Text="Asesor y/o Promotor" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Gerente" Value="5"></asp:ListItem>
                                        <asp:ListItem Text="Seleccionar" Value="-1" Selected="True"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="input-group">
                                    <div class="input-group-append">
                                        <div class="input-group-text">
                                            <span class="fas fa-envelope"></span>
                                        </div>
                                    </div>
                                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Correo electrónico" Autocomplete="off" onpaste="return false"></asp:TextBox>
                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" CssClass="text-red" ValidationGroup="change"
                                    ErrorMessage="Correo electrónico vacio" ControlToValidate="txtEmail"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ToolTip="Formato correo invalido"
                                    ControlToValidate="txtEmail" Display="Dynamic" ErrorMessage="Correo electrónico invalido"
                                    SetFocusOnError="True" CssClass="text-red text-xs"
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"> </asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="mb-2"></div>
                        <div class="col-md-12">
                            <div class="row">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <div class="alert alert-danger" runat="server" id="alert" visible="false">
                                            <button type="button" class="close" data-dismiss="alert" aria-hidden="true">
                                                ×</button>
                                            <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-12 mt-4">
                                <asp:Button ID="btnEnviar" runat="server" Text="Enviar" class="btn btn-primary btn-user btn-block" ValidationGroup="change" OnClick="btnEnviar_Click" />
                                <p class="mt-3 mb-1">
                                    <a href="login.aspx">Volver a iniciar sesión</a>
                                </p>
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </form>

    <!-- jQuery -->
    <script src="plugins/jquery/jquery.min.js"></script>
    <!-- Bootstrap 4 -->
    <script src="plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <!-- AdminLTE App -->
    <script src="dist/js/adminlte.min.js"></script>
</body>
</html>
