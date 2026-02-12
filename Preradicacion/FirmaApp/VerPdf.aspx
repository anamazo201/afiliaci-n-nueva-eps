<%@ Page Language="C#" AutoEventWireup="true" CodeFile="VerPdf.aspx.cs" Inherits="FirmaApp_VerPdf" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta charset="utf-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1" />
  <title>Ver Documento a Firmar | efirmaCL</title>
  <!-- Bootstrap CSS + Icons -->
  <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
  <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.5/font/bootstrap-icons.css" rel="stylesheet" />
  <style>
    body { padding-top: 56px; background: #f4f6f9; overflow: hidden; }
    .topbar { position: fixed; top:0; left:0; right:0; height:56px; background:#0d6efd; display:flex; align-items:center; padding:0 1rem; color:#fff; font-size:1.25rem; z-index:1030; }
    .sidebar { position:fixed; top:56px; bottom:0; width:220px; background:#f8f9fa; border-right:1px solid #dee2e6; padding-top:1rem; }
    .sidebar .nav-link { color:#495057; }
    .sidebar .nav-link.active { background:#e9ecef; font-weight:600; }
    .main-content { margin-top:0px; margin-left:220px; height:calc(100vh - 56px); display:flex; flex-direction:column; }
    .viewer-header { background:#fff; border-bottom:1px solid #dee2e6; padding:1rem; display:flex; justify-content:space-between; align-items:center; }
    .viewer-body { flex:1; position:relative; }
    .viewer-body iframe { position:absolute; top:0; left:0; width:100%; height:100%; border:none; }
  </style>
</head>
<body>
    <form id="form1" runat="server">
    <!-- Barra superior -->
    <div class="topbar">
      <i class="bi bi-file-earmark-text-fill me-2"></i>Solicitud de Firma
    </div>

    <!-- Sidebar menú pasos -->
    <nav class="sidebar">
      <ul class="nav flex-column">
        <li class="nav-item">
          <a id="lnkPaso1" class="nav-link" href="#">1. Instrucciones</a>
        </li>
        <li class="nav-item">
          <a id="lnkPaso2" class="nav-link active" href="#">2. Leer documento</a>
        </li>
        <li class="nav-item">
          <a id="lnkPaso3" class="nav-link" href="#">3. Firma</a>
        </li>
      </ul>
    </nav>

    <!-- Contenido principal -->
    <div class="main-content">
      <!-- Encabezado del visor -->
      <div class="viewer-header">
        <div>
          <small class="text-muted">Documento a firmar</small><br />
          <strong>Revise antes de continuar</strong>
        </div>
        <div>
         <%-- <asp:Button ID="btnDescargar" runat="server" Text="Descargar" CssClass="btn btn-outline-secondary me-2" OnClick="btnDescargar_Click" />--%>
          <asp:Button ID="btnContinuarFirma" runat="server" Text="Proceder a la firma" CssClass="btn btn-primary" OnClick="btnContinuarFirma_Click" />
            <asp:Label ID="Label1" runat="server" Text="Label" Visible="false"></asp:Label>
        </div>
      </div>
      <!-- Cuerpo con PDF embebido -->
      <div class="viewer-body">
        <asp:Literal ID="ltPdfViewer" runat="server" />
      </div>
    </div>
    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>

</body>
</html>
