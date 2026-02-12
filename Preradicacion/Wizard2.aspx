<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Wizard2.aspx.cs" Inherits="Wizard2" %>

<!DOCTYPE html>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1" />
  <title>Application Wizard</title>

  <!-- Bootstrap 5 CSS -->
  <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />

  <style>
    /* —— Wizard Nav —— */
    .wizard-nav .nav-link {
      position: relative;
      padding: .75rem 1rem;
      color: #6c757d;
      background: transparent;
    }
    .wizard-nav .nav-link.active {
      color: #fff;
      background-color: #20c997;
    }
    .wizard-nav .nav-link.completed {
      color: #20c997;
    }
    .wizard-nav .nav-link.completed::before {
      content: "✔";
      position: absolute;
      left: -.75rem; top: 50%;
      transform: translateY(-50%);
      font-size: .9rem;
      color: #20c997;
    }
    .wizard-nav .nav-link.active::before,
    .wizard-nav .nav-link.active::after {
      content: "";
      position: absolute; top: 50%;
      transform: translateY(-50%);
      width: 0; height: 0;
      
      /*border-top: .15rem solid transparent;*/
      /*border-bottom: .75rem solid transparent;*/
    }
    .wizard-nav .nav-link.active::before {
      left: -1rem;
      border-right: 1rem solid #20c997;
    }
    .wizard-nav .nav-link.active::after {
      right: -1rem;
      border-left: 1rem solid #20c997;
    }

    /* —— Contenido de pasos —— */
    .step-panel { display: none; }
    .step-panel.active { display: block; }
  </style>
</head>
<body class="bg-light">
  <form id="form1" runat="server" class="container py-5">

    <!-- Wizard Nav -->
    <ul class="nav wizard-nav justify-content-center mb-4" id="navSteps" runat="server">
      <li class="nav-item">
        <a id="navStep1" runat="server" href="#" class="nav-link">Paso 1</a>
      </li>
      <li class="nav-item">
        <a id="navStep2" runat="server" href="#" class="nav-link">Paso 2</a>
      </li>
        <li class="nav-item">
            <a id="navStep3" runat="server" href="#" class="nav-link">Paso 3</a>
        </li>
        <li class="nav-item">
            <a id="navStep4" runat="server" href="#" class="nav-link">Paso 4</a>
        </li>
    </ul>

    <!-- Validation summary -->
    <asp:ValidationSummary ID="vsSummary" runat="server" CssClass="text-danger mb-3" />

    <!-- Paso 1 -->
    <asp:Panel ID="pnlStep1" runat="server" CssClass="step-panel">
      <h5 class="mb-3">Paso 1: Datos básicos</h5>
      <div class="mb-3">
        <asp:Label runat="server" AssociatedControlID="txtNombre" Text="Nombre:" CssClass="form-label" />
        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" />
        <asp:RequiredFieldValidator ID="rfvNombre" runat="server"
            ControlToValidate="txtNombre"
            ErrorMessage="* Nombre obligatorio"
            ValidationGroup="vgStep1"
            Display="Dynamic"
            CssClass="text-danger" />
      </div>
      <asp:Button ID="btnNext1" runat="server" Text="Siguiente" CssClass="btn btn-primary"
          OnClick="btnNext1_Click" ValidationGroup="vgStep1" />
    </asp:Panel>

    <!-- Paso 2 -->
    <asp:Panel ID="pnlStep2" runat="server" CssClass="step-panel">
      <h5 class="mb-3">Paso 2: Contacto</h5>
      <div class="mb-3">
        <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Correo:" CssClass="form-label" />
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
        
      </div>
      <div class="d-flex justify-content-between">
        <asp:Button ID="btnPrev2" runat="server" Text="Atrás" CssClass="btn btn-secondary"
            OnClick="btnPrev2_Click" CausesValidation="false" />
        <asp:Button ID="btnNext2" runat="server" Text="Siguiente" CssClass="btn btn-success"
            OnClick="btnNext2_Click" ValidationGroup="vgStep2" />
      </div>
    </asp:Panel>

     <!-- Paso 3 -->
    <asp:Panel ID="pnlStep3" runat="server" CssClass="step-panel">
      <h5 class="mb-3">Paso 3: Contacto 3</h5>
      <div class="mb-3">
        <asp:Label runat="server" Text="Correo:" CssClass="form-label" />
        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" />
       
      </div>
      <div class="d-flex justify-content-between">
        <asp:Button ID="btnPrev3" runat="server" Text="Atrás" CssClass="btn btn-secondary"
            CausesValidation="false" OnClick="btnPrev3_Click" />
        <asp:Button ID="btnNext3" runat="server" Text="Finalizar" CssClass="btn btn-success"
            ValidationGroup="vgStep3" OnClick="btnNext3_Click" />
      </div>
    </asp:Panel>



  </form>

  <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
