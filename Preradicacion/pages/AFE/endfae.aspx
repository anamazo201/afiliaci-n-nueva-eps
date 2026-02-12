<%@ Page Language="C#" AutoEventWireup="true" CodeFile="endfae.aspx.cs" Inherits="pages_AFE_fin" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Afiliación realizada Satisfactoriamente - NuevaNet | PYS</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <style>
        body { background: #f8fafc; }
        .success-card {
            margin-top: 7vh;
            max-width: 430px;
            margin-left: auto;
            margin-right: auto;
            border-radius: 2rem;
            box-shadow: 0 0 40px 0 rgba(32, 36, 51, 0.07), 0 8px 32px 0 rgba(32, 36, 51, 0.07);
        }
        .logo-section {
            width: 110px;
            height: 54px;
            margin: 0 auto 1rem auto;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .logo-section img {
            max-height: 52px;
            max-width: 100%;
            object-fit: contain;
        }
        .icon-success {
            color: #27c281;
            font-size: 3.7rem;
            background: #e6f9f0;
            border-radius: 50%;
            width: 5.4rem;
            height: 5.4rem;
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0 auto 1.5rem auto;
            box-shadow: 0 0 0 8px #e6f9f0;
        }
        .btn-main {
            background-color: #0d6efd;
            color: #fff;
            border-radius: 2rem;
            font-weight: 500;
            padding: 0.6rem 2.2rem;
        }
        .btn-main:hover {
            background-color: #0946a6;
            color: #fff;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="success-card card p-4 shadow-sm">
                <!-- Espacio para el logo -->
                <div class="logo-section mb-2">
                    <!-- Reemplaza la ruta de la imagen por el logo de tu organización -->
                    <img src="../../dist/img/logo1.png" alt="Nueva Eps" />
                </div>
                <div class="icon-success mb-2">
                    <i class="bi bi-person-check"></i>
                </div>
                <div class="text-center">
                    <h2 class="mb-2 fw-bold" style="color: #212529;">¡Proceso exitoso!</h2>
                    <p class="mb-3 text-secondary" style="font-size: 1.08rem;">
                        El proceso de diligenciamiento de datos se realizó satisfactoriamente.</br>
                        <%--Hemos enviado un correo electrónico de confirmación con los detalles para realizar la firma digital.  --%>                      
                        </br>                       
                    </p>
                    ID de Trazabilidad: <asp:Label ID="lblIdTrazabilidad" Text="" runat="server" Font-Size="Large"  Font-Bold="true"></asp:Label> </br> 
                    <a href="../viewformafe.aspx" class="btn btn-main mt-2 shadow-sm">
                        <i class="bi bi-arrow-up me-2"></i>Ir al Dashboard
                    </a>
                </div>
                <hr class="mt-4 mb-3"/>
                <div class="text-center text-muted small" style="line-height:1.4;">
                    Si tiene alguna inquietud, por favor comuniquese con el administrador del sistema.
                </div>
            </div>
        </div>
    </form>
</body>
</html>