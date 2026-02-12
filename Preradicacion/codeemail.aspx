<%@ Page Language="C#" AutoEventWireup="true" CodeFile="codeemail.aspx.cs" Inherits="codeemail" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  <title>Validar código NuevaNet | PYS</title>
  <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
  <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" />
  <style>
    body { background: #ffffff; height: 100vh; }
    .card { border: none; border-radius: 1rem; box-shadow: 0 8px 24px rgba(0,0,0,0.1); }
    .code-input {
      width: 3rem;
      height: 3rem;
      font-size: 1.5rem;
      text-align: center;
      margin: 0 .25rem;
      border-radius: .5rem;
      border: 1px solid #ced4da;
    }   
    .html {
            background: url(dist/img/fondo.jpg) no-repeat center center fixed;
            background-size: cover;
            -moz-background-size: cover;
            -webkit-background-size: cover;
            -o-background-size: cover;
        }
     .alert-fixed {
          position: absolute;
          top: 1rem; left: 50%;
          transform: translateX(-50%);
          width: calc(100% - 2rem);
          max-width: 440px;
          z-index: 10;
    }
  </style>
</head>
<body class="d-flex justify-content-center align-items-center html">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <!-- PANEL DE ALERTA -->
        <asp:Panel ID="pnlAlert" runat="server" CssClass="alert alert-success alert-fixed" Visible="false">
          ✅ Código reenviado al correo.
        </asp:Panel>
        <div class="card p-4 text-center" style="width: 95%;">
             <h4 class="mb-4 font-weight-bold text-center">Verifique Su Correo Electrónico</h4> 
            <h6 class="mb-4">Ingresa el código de 6 dígitos enviado a: <asp:Label ID="lblEmail" runat="server"></asp:Label> </h6>

              <div class="d-flex justify-content-center mb-4">
                <asp:TextBox ID="txtDigit1" runat="server" CssClass="code-input" MaxLength="1" onkeypress="ValorNum();" autocomplete="off" />
                <asp:TextBox ID="txtDigit2" runat="server" CssClass="code-input" MaxLength="1" onkeypress="ValorNum();" autocomplete="off"/>
                <asp:TextBox ID="txtDigit3" runat="server" CssClass="code-input" MaxLength="1" onkeypress="ValorNum();" autocomplete="off"/>
                <asp:TextBox ID="txtDigit4" runat="server" CssClass="code-input" MaxLength="1" onkeypress="ValorNum();" autocomplete="off"/>
                <asp:TextBox ID="txtDigit5" runat="server" CssClass="code-input" MaxLength="1" onkeypress="ValorNum();" autocomplete="off"/>
                <asp:TextBox ID="txtDigit6" runat="server" CssClass="code-input" MaxLength="1" onkeypress="ValorNum();" autocomplete="off"/>
              </div>

             <%--<h6 class="mt-2 text-center">¿No ha recibido el código?<a class="text-reset font-weight-bold "> Solicite uno nuevo</a></h6> --%>
            <div class="mb-3">
                ¿No ha recibido el código?
                <!-- LINKBUTTON QUE DESENCADENA POSTBACK -->
                <asp:LinkButton  ID="lnkResend" runat="server" CssClass="font-weight-bold" Font-Underline="true"
                  OnClick="lnkResend_Click">
                  Solicite uno nuevo
                </asp:LinkButton>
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
              <asp:Button ID="btnValidate" runat="server" Text="Validar código"
                          CssClass="btn btn-primary btn-block"
                          OnClick="btnValidate_Click" Enabled="false" />
             
              <asp:Label ID="lblError" runat="server" CssClass="text-danger mt-3 d-block" />

            </div>
    </form>
    <script src="https://code.jquery.com/jquery-3.5.1.slim.min.js"></script>
  <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.5.2/dist/js/bootstrap.bundle.min.js"></script>
  <script>
      // Mismo comportamiento JS para avanzar foco y habilitar botón
      const inputs = [
            document.getElementById('<%= txtDigit1.ClientID %>'),
            document.getElementById('<%= txtDigit2.ClientID %>'),
            document.getElementById('<%= txtDigit3.ClientID %>'),
            document.getElementById('<%= txtDigit4.ClientID %>'),
            document.getElementById('<%= txtDigit5.ClientID %>'),
            document.getElementById('<%= txtDigit6.ClientID %>')
        ];
    const btn = document.getElementById('<%= btnValidate.ClientID %>');

      inputs.forEach((input, idx) => {
          input.addEventListener('input', () => {
              if (input.value.length === 1 && idx < inputs.length - 1) {
                  inputs[idx + 1].focus();
              }
              const allFilled = inputs.every(i => i.value.length === 1);
              btn.disabled = !allFilled;
          });
          input.addEventListener('keydown', e => {
              if (e.key === 'Backspace' && !input.value && idx > 0) {
                  inputs[idx - 1].focus();
              }
          });
      });
  </script>
     <script src="https://code.jquery.com/jquery-3.5.1.min.js"></script>
    <script>
        // Al cargarse la página, si el panel de alerta está visible, autoocúltalo tras 4 segundos
        $(function () {
            var alertId = '<%= pnlAlert.ClientID %>';
        var $alert = $('#' + alertId);
        if ($alert.is(':visible')) {
            setTimeout(function () {
                $alert.fadeOut(400);
            }, 4000);
        }
    });
    </script>
    <script src="<%=Page.ResolveUrl("~/dist/js/Utilities.js")%>"></script>
</body>
</html>
