<%@ Page Language="C#" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="login" %>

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
    <!-- icheck bootstrap 
    <link rel="stylesheet" href="plugins/icheck-bootstrap/icheck-bootstrap.min.css">-->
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
         .card {
              border:none;
              border-radius: 0.5rem;
              box-shadow: 0 4px 25px rgba(0,0,0,0.1);
            }
    </style>

    <script>
            function togglePassword(clientId, el) {
                var input = document.getElementById(clientId);
                var icon = el.querySelector("i");
                if (input.type === "password") {
                    input.type = "text";
                    icon.classList.remove("bi-eye");
                    icon.classList.add("bi-eye-slash");
                } else {
                    input.type = "password";
                    icon.classList.remove("bi-eye-slash");
                    icon.classList.add("bi-eye");
                }
            }
    </script>

    <style>
        

        /* estilo del ojito flotante */
        .toggle-password {
            position: absolute;
            top: 50%;
            right: 12px;
            transform: translateY(-50%);
            cursor: pointer;
            color: #6c757d;
            font-size: 18px;
            opacity: 0.8;
        }
        .toggle-password:hover {
            opacity: 1;
            color: #000;
        }
        </style>

    <script src="https://www.google.com/recaptcha/api.js" async defer></script>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.5/font/bootstrap-icons.css">
</head>
<body class="hold-transition login-page html">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class="row justify-content-center card">
            <div class="login-box">
                <div class="card card-outline">
                    <div class="card-header text-center">
                        <div class="image">
                            <img class="img-fluid" src="dist/img/logo1.png" />
                        </div>                      
                    </div>
                    <div class="card-body">
                       <%-- <h4 class="login-box-msg font-weight-bold">INICIAR SESIÓN</h4>--%>
                        <div class="input-group mb-3">
                            <div class="input-group-prepend">
                                <span class="input-group-text bg-white border-right-0">
                                    <i class="bi bi-person-fill"></i>
                                </span>
                            </div>
                            <asp:TextBox ID="txtNoDocumento" runat="server" CssClass="form-control" placeholder="Código asesor" Autocomplete="off"></asp:TextBox>
                        </div>

                        <div class="input-group mb-3">
                            <div class="input-group-prepend">
                                <span class="input-group-text bg-white border-right-0">
                                    <i class="bi bi-people-fill"></i>
                                </span>
                            </div>
                            <asp:DropDownList ID="drpRol" runat="server" CssClass="form-control form-control-user">
                            </asp:DropDownList>
                        </div>

                        <div class="input-group mb-3">
                            <div class="input-group-prepend">
                                <span class="input-group-text bg-white border-right-0">
                                    <i class="bi bi-lock-fill"></i>
                                </span>
                            </div>
                            <asp:TextBox ID="txtContraseña" runat="server" placeholder="Contraseña" CssClass="form-control" MaxLength="16" Autocomplete="off" onpaste="return false" TextMode="Password"></asp:TextBox>
                            <!-- Ojito flotante -->
                            <span class="toggle-password" onclick="togglePassword('<%= txtContraseña.ClientID %>', this)">
                                <i class="bi bi-eye"></i>
                            </span>
                        </div>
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
                            <!-- /.col -->
                            <div class="col-12">
                                <%--<div class="col-sm-3">
                                <div class="g-recaptcha" data-sitekey="6LdwgzEqAAAAAMcArZkH8kpnPh_QPSdsMThU5ICN"></div>
                                </div>--%>                                                             
                                <asp:Button ID="btnLogin" runat="server" Text="INICIAR SESIÓN" class="btn btn-primary btn-user btn-block" OnClick="btnLogin_Click" />
                                 <div class="text-right mt-1">
                                    <a href="remembercode.aspx" class="">¿Olvidaste la contraseña?</a>
                                  </div>
                                <hr />
                                <div class="text-center text-muted text-md">
                                    Copyright &copy; <%= DateTime.Now.Year %> <b>NuevaNet</b> - V.3.6.0.0                                   
                                    PROCESOS & SERVICIOS S.A.S.
                                </div>                                
                            </div>
                        </div>
                    </div>
                    <!-- /.card-body -->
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
