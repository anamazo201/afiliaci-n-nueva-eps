<%@ Page Language="C#" AutoEventWireup="true" CodeFile="imgfirma2.aspx.cs" Inherits="imgfirma" %>

<!DOCTYPE html>
<html lang="es">
<head>
    <title>Firma Digital Mejorada</title>
    
    <!-- Librerías necesarias -->
    <script src="https://cdn.jsdelivr.net/npm/signature_pad@2.3.2/dist/signature_pad.min.js"></script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <style>
        #signature-container {
            text-align: center;
            margin-top: 20px;
        }

        #signature-pad {
            border: 2px solid black;
            width: 100%;
            max-width: 500px; /* Tamaño máximo */
            height: 250px;
            background-color: white;
        }

        .btn-container {
            margin-top: 10px;
        }

        button {
            margin: 5px;
            padding: 10px;
            font-size: 16px;
            cursor: pointer;
        }
    </style>
</head>
<body>

    <form id="form1" runat="server">
        <div id="signature-container">
            <canvas id="signature-pad"></canvas>
            <br />

            <div class="btn-container">
                <button type="button" id="clear">Borrar</button>
                <button type="button" id="save">Guardar Firma</button>
               <%-- <input type="color" id="colorPicker" value="#000000" />--%>
            </div>
        </div>
    </form>

    <script>
        document.addEventListener("DOMContentLoaded", function () {
            var canvas = document.getElementById("signature-pad");
            var signaturePad = new SignaturePad(canvas, {
                minWidth: 0.8, // Grosor mínimo del trazo
                maxWidth: 2.5, // Grosor máximo del trazo
                velocityFilterWeight: 0.3, // Menos suavizado para más precisión
                penColor: "black"
            });

            // Función para ajustar el tamaño del canvas
            function resizeCanvas() {
                var ratio = Math.max(window.devicePixelRatio || 1, 1);
                canvas.width = canvas.offsetWidth * ratio;
                canvas.height = canvas.offsetHeight * ratio;
                canvas.getContext("2d").scale(ratio, ratio);
                signaturePad.clear();
            }

            resizeCanvas(); // Ajustar tamaño al cargar

            // Borrar firma
            document.getElementById("clear").addEventListener("click", function () {
                signaturePad.clear();
            });

            // Cambiar color de la firma
            document.getElementById("colorPicker").addEventListener("change", function () {
                signaturePad.penColor = this.value;
            });

            // Guardar firma
            document.getElementById("save").addEventListener("click", function () {
                if (!signaturePad.isEmpty()) {
                    var signatureData = signaturePad.toDataURL("image/png");

                    $.ajax({
                        type: "POST",
                        url: "imgfirma2.aspx/GuardarFirma",
                        data: JSON.stringify({ imageData: signatureData }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            alert("✅ Firma guardada con éxito: " + response.d);
                        },
                        error: function (xhr, status, error) {
                            console.error(xhr.responseText);
                        }
                    });

                } else {
                    alert("⚠️ Por favor, firma antes de guardar.");
                }
            });

            // Asegurar compatibilidad con dispositivos táctiles
            window.addEventListener("resize", resizeCanvas);
        });
    </script>

</body>
</html>