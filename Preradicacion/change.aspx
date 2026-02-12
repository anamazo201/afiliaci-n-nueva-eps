<%@ Page Language="C#" AutoEventWireup="true" CodeFile="change.aspx.cs" Inherits="login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>NuevaNet | PYS</title>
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
            background: url(dist/img/change.jpg) no-repeat center center fixed;
            background-size: cover;
            -moz-background-size: cover;
            -webkit-background-size: cover;
            -o-background-size: cover;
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
                            <img class="img-fluid" src="dist/img/logo1.png" />
                        </div>
                    </div>
                    <div class="card-body">
                        <%--<p class="login-box-msg font-weight-bold"></p>--%>
                        <h4 class="login-box-msg font-weight-bold">CAMBIO DE CLAVE</h4>
                        <div class="row">
                             <div class="col-md-12 col-lg-12">
                            <div class="input-group mb-3">
                                <div class="input-group-append">
                                    <div class="input-group-text">
                                        <span class="fas fa-lock"></span>
                                    </div>
                                </div>
                                <asp:TextBox ID="txtContraseña" runat="server" CssClass="form-control" MaxLength="16" placeholder="Nueva Contraseña" Autocomplete="off" onpaste="return false" TextMode="Password"></asp:TextBox>                               
                            
                            </div>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="change"
                                    ErrorMessage="Contraseña vacia" ControlToValidate="txtContraseña"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                      
                        <div class="row">
                             <div class="col-md-12 col-lg-12">
                                <div class="input-group">
                                    <div class="input-group-append">
                                        <div class="input-group-text">
                                            <span class="fas fa-lock"></span>
                                        </div>
                                    </div>
                                    <asp:TextBox ID="txtNuevaContraseña" runat="server" CssClass="form-control" MaxLength="16" placeholder="Confirmar Contraseña" Autocomplete="off" onpaste="return false" TextMode="Password"></asp:TextBox>                                 
                                </div>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="text-red text-xs" ValidationGroup="change"
                                        ErrorMessage="Confirmación vacia" ControlToValidate="txtNuevaContraseña"></asp:RequiredFieldValidator>
                            </div>                            
                        </div>
                        <br />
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
                            <div class="col-12">
                                <asp:Button ID="btnLogin" runat="server" Text="Cambiar Clave" class="btn btn-primary btn-user btn-block" OnClick="btnLogin_Click" ValidationGroup="change" />
                                <p class="mt-3 mb-1">
                                    <a href="login.aspx">Volver al inicio</a>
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
