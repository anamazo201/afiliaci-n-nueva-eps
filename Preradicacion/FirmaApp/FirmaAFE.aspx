<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FirmaAFE.aspx.cs" Inherits="FirmaAFE" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Firmar Documento | efirmaCL</title>
     <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css"
        rel="stylesheet" />
    
    <script src="https://cdn.jsdelivr.net/npm/signature_pad@4.1.5/dist/signature_pad.umd.min.js">
    </script>
    <style>
        #signature-pad {
            border: 1px solid #ccc;
            width: 100%;
            height: 200px;
        }

        .btn-block {
            width: 100%;
        }
    </style>

    <style>
        body{
              padding-top:56px;              /* la altura real de .topbar */
              background:#f4f6f9;
              overflow:auto;                  /* <- antes estaba hidden */
              min-height:100dvh;              /* usa viewport real en móviles */
              -webkit-overflow-scrolling:touch;
            }
        /* Sidebar: ocúltala en móviles */
            @media (max-width: 992px){
              .sidebar{ display:none; }
            }
            /* Wrapper principal debajo del topbar: ocupa alto visible sin cortar */
            .page-wrap{
              min-height:calc(100dvh - 56px); /* alto total menos topbar */
              padding-bottom:env(safe-area-inset-bottom, 16px); /* notch iOS */
            }
            /* Centrado del card y ancho máximo cómodo */
            .card.signature-card{
              max-width:600px;
              width:100%;
              margin:0 auto;
            }
        .topbar { position: fixed; top:0; left:0; right:0; height:56px; background:#0d6efd; display:flex; align-items:center; padding:0 1rem; color:#fff; font-size:1.25rem; z-index:1030; }
        .sidebar { position:fixed; top:56px; bottom:0; width:220px; background:#f8f9fa; border-right:1px solid #dee2e6; padding-top:1rem; }
        .sidebar .nav-link { color:#495057; }
        .sidebar .nav-link.active { background:#e9ecef; font-weight:600; }
        .main-content { margin-top:56px; margin-left:220px; height:calc(100vh - 56px); display:flex; flex-direction:column; }
        .viewer-header { background:#fff; border-bottom:1px solid #dee2e6; padding:1rem; display:flex; justify-content:space-between; align-items:center; }
        .viewer-body { flex:1; position:relative; }
        .viewer-body iframe { position:absolute; top:0; left:0; width:100%; height:100%; border:none; }

        #signature-pad { border: 1px solid #ccc; width: 100%; height: 200px; touch-action: none;}
        @media (max-width: 480px){
              #signature-pad{ height:160px; }
            }
      /*  .tab-pane { padding-top: 1rem; }*/
        .nav-tabs .nav-link.active { color: #0d6efd !important; border-color: #0d6efd #0d6efd #fff; }

  </style>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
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
              <a id="lnkPaso2" class="nav-link" href="#">2. Leer documento</a>
            </li>
            <li class="nav-item">
              <a id="lnkPaso3" class="nav-link active" href="#">3. Firma</a>
            </li>
          </ul>
        </nav>
        <div class="page-wrap d-flex justify-content-center align-items-center bg-light">
            <div class="card signature-card shadow-sm w-100">
                <div class="card-header bg-white border-bottom-0 text-center">
                    <img src="../dist/img/efirmacl.png" alt="efirmacl" style="height: 40px;" class="mb-2" />
                    <h5 class="mb-0">Firma de Documento</h5>
                    <small class="text-muted">Token: <%= hfToken.Value %> &nbsp;|&nbsp; Rol: <%= hfSlot.Value=="1"?"Afiliado":"Empleador" %></small>
                </div>
                <div class="card-body">
                    <!-- Tabs: Dibujar, Imagen -->
                    <ul class="nav nav-tabs mb-3" id="signatureTab" role="tablist">
                        <li class="nav-item" role="presentation">
                            <button class="nav-link active" id="draw-tab" data-bs-toggle="tab" data-bs-target="#draw" type="button" role="tab" aria-controls="draw" aria-selected="true">
                                Dibujar
                            </button>
                        </li>
                        <li class="nav-item" role="presentation">
                            <button class="nav-link" id="image-tab" data-bs-toggle="tab" data-bs-target="#image" type="button" role="tab" aria-controls="image" aria-selected="false">
                                Imagen
                            </button>
                        </li>
                    </ul>
                    <div class="tab-content" id="signatureTabContent">
                      <!-- TAB DIBUJAR -->
                        <div class="tab-pane fade show active" id="draw" role="tabpanel" aria-labelledby="draw-tab">
                            <p class="text-center text-secondary mb-2">
                                Use su dedo o ratón para firmar dentro del recuadro.                                
                            </p>
                            <div id="signature-container" class="border rounded mb-2" style="position: relative;">
                                <canvas id="signature-pad" style="width: 100%; height: 200px;"></canvas>
                            </div>
                            <%--<div class="d-flex justify-content-between">
                                
                            </div>--%>
                        </div>

                        <!-- TAB IMAGEN -->
                        <div class="tab-pane fade" id="image" role="tabpanel" aria-labelledby="image-tab">
                            <div class="border rounded mb-2 d-flex align-items-center justify-content-center" style="min-height:200px;">
                                <input type="file" id="uploadImage" accept="image/png, image/jpeg" class="form-control" style="max-width:250px;" />
                            </div>
                            <div class="text-center text-muted small mb-2">Seleccionar o Arrastrar Imagen</div>
                        </div>
                    </div>
                   <div class="mt-3 d-flex justify-content-between">
                       <button id="btnUndo" type="button" class="btn btn-outline-secondary flex-fill me-2">
                            <i class="bi bi-arrow-counterclockwise"></i> Deshacer
                        </button>
                       <button id="btnClear" type="button" class="btn btn-outline-secondary flex-fill me-2">
                            <i class="bi bi-trash"></i>Limpiar
                        </button>
                        <asp:Button 
                              ID="btnSave" runat="server"
                              CssClass="btn btn-primary flex-fill ms-2"
                              OnClientClick="return saveSignature();"
                              OnClick="btnSave_Click"
                              Text="Enviar Firma" />
                       <asp:Button ID="btnFirma2" runat="server" Text="Firma2" Visible="false" OnClick="btnFirma2_Click" />
                   </div> 
                    <asp:HiddenField ID="hfToken" runat="server" />
                    <asp:HiddenField ID="hfSlot" runat="server" />
                    <asp:HiddenField ID="hfSignatureData" runat="server" />
                    <asp:HiddenField ID="hfDeviceInfo" runat="server" />
                </div>
                <div class="card-footer text-center small text-muted">
                    La firma quedará registrada y vinculada a este documento.
                </div>
            </div>
        </div>     
    </form>
    
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
    <script>
        // Referencias
        var canvas = document.getElementById('signature-pad');
        var signaturePad;
        var imageLoadedOnCanvas = false;

        function resizeCanvas() {
            canvas = document.getElementById('signature-pad');
            var ratio = window.devicePixelRatio || 1;
            var width = canvas.offsetWidth;
            var height = canvas.offsetHeight;
            canvas.width = width * ratio;
            canvas.height = height * ratio;
            canvas.getContext("2d").setTransform(ratio, 0, 0, ratio, 0, 0);
        }

        // Inicia SignaturePad y eventos
        function initSignaturePad() {
            resizeCanvas();
            signaturePad = new SignaturePad(canvas, {
                backgroundColor: 'rgba(255,255,255,0)',
                //minWidth: 1.5,
                minWidth: 1.2,
                //maxWidth: 3.5,
                maxWidth: 3.2,
                //penColor: 'rgba(33,37,41,0.9)',
                penColor: 'rgba(30, 30, 30, 1.0)',
                //velocityFilterWeight: 0.5
                velocityFilterWeight: 0.4
            });
            // Botón Borrar
            document.getElementById('btnClear').onclick = function () {
                signaturePad.clear();
                imageLoadedOnCanvas = false; // Resetea el estado
            };
        }

        function getScaledSignatureDataUrl(maxWidth) {
            var srcCanvas = canvas;

            if (!maxWidth || srcCanvas.width <= maxWidth) {
                return srcCanvas.toDataURL('image/png');
            }

            var scale = maxWidth / srcCanvas.width;
            var targetWidth = maxWidth;
            var targetHeight = Math.round(srcCanvas.height * scale);

            var outCanvas = document.createElement('canvas');
            outCanvas.width = targetWidth;
            outCanvas.height = targetHeight;

            var outCtx = outCanvas.getContext('2d');
            outCtx.drawImage(srcCanvas, 0, 0, targetWidth, targetHeight);

            return outCanvas.toDataURL('image/png');
        }

        // Cargar imagen en el canvas (pestaña Imagen)
        function loadImageOnCanvas(file) {
            var reader = new FileReader();
            reader.onload = function (evt) {
                var img = new Image();
                img.onload = function () {
                    signaturePad.clear();
                    var ctx = canvas.getContext("2d");
                    ctx.clearRect(0, 0, canvas.width, canvas.height);

                    // Escalar imagen para que quepa en el canvas
                    var scale = Math.min(canvas.width / img.width, canvas.height / img.height);
                    var scaledWidth = Math.round(img.width * scale);
                    var scaledHeight = Math.round(img.height * scale);

                    var x = Math.round((canvas.width - scaledWidth) / 2);
                    var y = Math.round((canvas.height - scaledHeight) / 2);

                    // Quitar fondo usando el color de las esquinas (gris/blanco)
                    var tempCanvas = removeBackgroundByCornerColor(img, scaledWidth, scaledHeight, 55, 25);

                    // Pegar en el canvas principal
                    ctx.drawImage(tempCanvas, x, y, scaledWidth, scaledHeight);

                    imageLoadedOnCanvas = true;
                };
                img.src = evt.target.result;
            };
            reader.readAsDataURL(file);
        }

        document.getElementById('btnUndo').onclick = function () {
            var data = signaturePad.toData();
            if (data) {
                data.pop(); // Elimina el último trazo
                signaturePad.fromData(data);
            }
        };

        // Método llamado por OnClientClick del botón "Enviar Firma"
        function saveSignature() {
            // Captura token y slot de la URL (por si hace falta)
            var params = new URLSearchParams(window.location.search);
            document.getElementById('<%= hfToken.ClientID %>').value = params.get('token') || '';
            document.getElementById('<%= hfSlot.ClientID %>').value = params.get('slot') || '';

            if (signaturePad.isEmpty() && !imageLoadedOnCanvas) {
                alert('Por favor firme primero (dibuje o cargue una imagen).');
                return false; // Cancela postback
            }

            // Recoger info de dispositivo
            var deviceInfo = [
                "UserAgent: " + navigator.userAgent,
                "Platform: " + navigator.platform,
                "Language: " + navigator.language
            ].join(" | ");
            document.getElementById('<%= hfDeviceInfo.ClientID %>').value = deviceInfo;

            //document.getElementById('<%= hfSignatureData.ClientID %>').value = signaturePad.toDataURL('image/png');

            // Firma reducida y con fondo transparente
            var dataUrl = getScaledSignatureDataUrl(400); // ajusta 400 si quieres
            document.getElementById('<%= hfSignatureData.ClientID %>').value = dataUrl;
            return true;
        }

        function removeBackgroundByCornerColor(img, width, height, tolerance = 50, feather = 25) {
            var tempCanvas = document.createElement('canvas');
            tempCanvas.width = width;
            tempCanvas.height = height;
            var ctx = tempCanvas.getContext('2d');

            // Dibujar la imagen en el tamaño deseado
            ctx.drawImage(img, 0, 0, width, height);

            var imageData = ctx.getImageData(0, 0, width, height);
            var data = imageData.data;

            // --- 1. Calcular color promedio de las 4 esquinas (el fondo) ---
            function samplePixel(x, y) {
                var idx = (y * width + x) * 4;
                return {
                    r: data[idx],
                    g: data[idx + 1],
                    b: data[idx + 2]
                };
            }

            var samples = [
                samplePixel(0, 0),
                samplePixel(width - 1, 0),
                samplePixel(0, height - 1),
                samplePixel(width - 1, height - 1)
            ];

            var bg = { r: 0, g: 0, b: 0 };
            for (var s = 0; s < samples.length; s++) {
                bg.r += samples[s].r;
                bg.g += samples[s].g;
                bg.b += samples[s].b;
            }
            bg.r /= samples.length;
            bg.g /= samples.length;
            bg.b /= samples.length;

            // --- 2. Eliminar píxeles similares al color de fondo ---
            for (var i = 0; i < data.length; i += 4) {
                var r = data[i];
                var g = data[i + 1];
                var b = data[i + 2];

                var dr = r - bg.r;
                var dg = g - bg.g;
                var db = b - bg.b;

                var dist = Math.sqrt(dr * dr + dg * dg + db * db); // distancia al color del fondo

                if (dist < tolerance) {
                    // fondo
                    if (dist < (tolerance - feather)) {
                        // completamente transparente
                        data[i + 3] = 0;
                    } else {
                        // zona de transición (fade)
                        var factor = (dist - (tolerance - feather)) / feather; // 0..1
                        var alpha = 255 * (1 - factor);
                        data[i + 3] = Math.max(0, Math.min(255, alpha));
                    }
                }
                // dist >= tolerance -> se considera parte de la firma
            }

            ctx.putImageData(imageData, 0, 0);
            return tempCanvas;
        }

        // Inicia componentes al cargar página
        window.addEventListener('load', function () {
            setTimeout(initSignaturePad, 200);

            // Evento para input de imagen
            var uploadInput = document.getElementById('uploadImage');
            if (uploadInput) {
                uploadInput.addEventListener('change', function (e) {
                    if (e.target.files && e.target.files[0]) {
                        loadImageOnCanvas(e.target.files[0]);
                        // Cambia a la pestaña "Dibujar" después de cargar la imagen
                        var triggerTab = document.querySelector('[data-bs-target="#draw"]');
                        if (triggerTab) new bootstrap.Tab(triggerTab).show();
                    }
                });
            }
        });

        // Ajustar tamaño de canvas si se redimensiona ventana
        window.addEventListener('resize', function () {
            setTimeout(function () {
                if (signaturePad) {
                    var data = signaturePad.toData();
                    resizeCanvas();
                    signaturePad.fromData(data);
                } else {
                    resizeCanvas();
                }
            }, 100);
        });

    </script>
   
</body>
</html>
