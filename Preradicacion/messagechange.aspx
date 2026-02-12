<%@ Page Language="C#" AutoEventWireup="true" CodeFile="messagechange.aspx.cs" Inherits="login" %>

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
                <div class="content">
                  <div class="container-fluid">
                    <div class="row">
                      
                      <!-- /.col-md-6 -->
                      <div class="col-lg-12">
                        <div class="card card-info">
                          <div class="card-header">
                            <h5 class="m-0">Mensaje de Confirmación</h5>
                          </div>
                          <div class="card-body">                           
                            <p class="card-text">El cambio de clave se ejecutó correctamente.</p>
                            <a href="login.aspx" class="btn btn-primary btn-sm">Ir al Inicio</a>
                          </div>
                        </div>

                        
                      </div>
                      <!-- /.col-md-6 -->
                    </div>
                    <!-- /.row -->
                  </div><!-- /.container-fluid -->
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
