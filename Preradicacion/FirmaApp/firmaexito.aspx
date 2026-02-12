<%@ Page Language="C#" AutoEventWireup="true" CodeFile="firmaexito.aspx.cs" Inherits="FirmaApp_firmaexito" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Firma registrada correctamente | efirmaCL</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <style>
        body { background: #f8fafc; }
        .success-card {
            margin-top: 7vh;
            max-width: 420px;
            margin-left: auto;
            margin-right: auto;
            border-radius: 2rem;
            box-shadow: 0 0 40px 0 rgba(32, 36, 51, 0.07), 0 8px 32px 0 rgba(32, 36, 51, 0.07);
        }
        .icon-success {
            color: #27c281;
            font-size: 4.2rem;
            background: #e6f9f0;
            border-radius: 50%;
            width: 6rem;
            height: 6rem;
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
                <div class="icon-success mb-3">
                    <i class="bi bi-check2-circle"></i>
                </div>
                <div class="text-center">
                    <h2 class="mb-2 fw-bold" style="color: #212529;">¡Firma registrada con éxito!</h2>
                    <p class="mb-3 text-secondary" style="font-size: 1.08rem;">
                        Su firma ha sido vinculada al documento y registrada correctamente.<br>
                        <span class="fw-semibold">¡Gracias por utilizar nuestro servicio digital seguro!</span>
                    </p>
                    <a href="https://www.nuevaeps.com.co/" class="btn btn-primary flex-fill ms-2">
                        <i class="bi bi-house me-2"></i>Salir
                    </a>
                </div>
                <hr class="mt-4 mb-3"/>
                <div class="text-center text-muted small" style="line-height:1.4;">
                    Gracias por utilizar nuestro servicio de firma digital.<b> efirmaCL</b>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
