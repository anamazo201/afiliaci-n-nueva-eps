<%@ Page Language="C#" AutoEventWireup="true" CodeFile="inicio.aspx.cs" Inherits="FirmaApp_inicio" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Paso a paso Firma Virtual | efirmaCL</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        /* Pantalla completa semitransparente detrás del modal */
        .overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100vw;
            height: 100vh;
            /*background: rgba(0,0,0,0.4);*/
            display: flex;
            justify-content: center;
            align-items: center;
            z-index: 1050;
        }
        /* Card centrada */
        .instruction-card {
            max-width: 600px;
            width: 90%;
            background: #fff;
            border-radius: .5rem;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            overflow: hidden;
        }

            .instruction-card .card-header {
                background-color: #0d6efd; /* azul Bootstrap primary */
                color: #fff;
                font-size: 1.25rem;
                padding: 1rem 1.5rem; /* antes .75rem, ahora 1rem top/bottom */
            }

            .instruction-card .card-body {
                padding: 1.5rem 1.75rem; /* antes 1rem, ahora 1.5rem */
            }

                .instruction-card .card-body p,
                .instruction-card .card-body ol {
                    margin-bottom: 1rem;
                }

                .instruction-card .card-body li {
                    margin-bottom: .75rem;
                }

            .instruction-card .card-footer {
                padding: 1rem 1.5rem; /* antes .75rem, ahora 1rem */
            }

            .instruction-card .step-badge {
                background-color: #0d6efd;
                color: #fff;
                border-radius: 50%;
                width: 2rem;
                height: 2rem;
                display: inline-flex;
                align-items: center;
                justify-content: center;
                margin-right: 1rem; /* un poco más de separación */
                font-weight: bold;
            }

            .instruction-card .card-footer .btn {
                margin-top: .5rem;
                padding: .5rem 1.5rem;
            }

        .topbar {
            position: fixed;
            top: 0;
            left: 0;
            right: 0;
            height: 56px;
            background-color: #007bff;
            z-index: 1030;
            display: flex;
            align-items: center;
            padding: 0 1rem;
            color: white;
            font-size: 1.25rem;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Barra superior fija -->
        <div class="topbar">
            <i class="bi bi-file-earmark-text-fill me-2"></i>
            Solicitud de Firma
        </div>
        <!-- Overlay + Modal -->
        <div class="overlay">
            <div class="instruction-card">
                <div class="card-header d-flex justify-content-between align-items-center">
                    <span>Paso a paso para anexar la firma virtual</span>

                </div>
                <div class="card-body">
                    <p class="text-secondary">
                        Firmar el formulario de afiliación es muy sencillo, sigue los pasos que te indicaremos a continuación:
            
                    </p>
                    <ol class="list-unstyled">
                        <li class="d-flex align-items-start">
                            <div class="step-badge">1</div>
                            <div>Dar clic en el botón "Empezar"</div>
                        </li>
                       
                        <li class="d-flex align-items-start">
                            <div class="step-badge">2</div>
                            <div>Leer los datos y dar clic en el botón "Proceder a la firma"</div>
                        </li>
                        <li class="d-flex align-items-start">
                            <div class="step-badge">3</div>
                            <div>Luego realiza tu firma en el recuadro y da clic en el botón "Enviar firma"</div>
                        </li>
                        <li class="d-flex align-items-start">
                            <div class="step-badge">4</div>
                            <div>Para finalizar, da clic en el botón "Continuar"</div>
                        </li>
                    </ol>
                </div>
                <div class="card-footer text-center">
                    <p class="small text-muted mb-2">
                        Para continuar con el proceso por favor de clic en el botón "Empezar"
                    </p>
                    <asp:Button ID="btnContinuar" runat="server" Text="Empezar"
                        CssClass="btn btn-primary px-4" OnClick="btnContinuar_Click" />
                </div>
            </div>
        </div>
    </form>

    <!-- Bootstrap Bundle JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
