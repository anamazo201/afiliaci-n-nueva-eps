<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Message.aspx.cs" Inherits="FirmaApp_Message" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
     <title>Error al procesar la firma</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <style>
        body { background: #f8fafc; }
        .error-card {
            margin-top: 7vh;
            max-width: 420px;
            margin-left: auto;
            margin-right: auto;
            border-radius: 2rem;
            box-shadow: 0 0 40px 0 rgba(32, 36, 51, 0.07), 0 8px 32px 0 rgba(32, 36, 51, 0.07);
        }
        .icon-error {
            color: #ff4954;
            font-size: 4.2rem;
            background: #fff0f0;
            border-radius: 50%;
            width: 6rem;
            height: 6rem;
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0 auto 1.5rem auto;
            box-shadow: 0 0 0 8px #fff0f0;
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
            <div class="error-card card p-4 shadow-sm">
                <div class="icon-error mb-3">
                    <i class="bi bi-x-circle"></i>
                </div>
                <div class="text-center">
                    <h2 class="mb-2 fw-bold" style="color: #212529;">No se pudo completar la firma</h2>
                    <p class="mb-3 text-secondary" style="font-size: 1.08rem;">
                       <asp:Literal ID="ltMessage" runat="server" />
                    </p>
                </div>
                <hr class="mt-4 mb-3"/>
                <div class="text-center text-muted small" style="line-height:1.4;">
                    Si el problema persiste, contacte al soporte de su organización o cierre esta ventana y vuelva a la plataforma principal.<br/>
                    <span class="d-block mt-2">Gracias por utilizar nuestro servicio de firma digital. <b> efirmaCL</b></span>
                </div>
            </div>
        </div>
        <%--<div class="card shadow-sm">
            <div class="card-body text-center">
                <asp:Literal ID="ltMessage" runat="server" />
                <asp:Button
                    ID="btnContinue"
                    runat="server"
                    Text="Aceptar"
                    CssClass="btn btn-primary mt-4 px-4"
                    OnClick="btnContinue_Click" />
            </div>
        </div>--%>
    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
