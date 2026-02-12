<%@ Page Language="C#" AutoEventWireup="true" CodeFile="imgfirma.aspx.cs" Inherits="imgfirma" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <title>Firma Digital</title>
    
    <!-- Librerías necesarias -->
     <script src="https://cdn.jsdelivr.net/npm/signature_pad@2.3.2/dist/signature_pad.min.js"></script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    
    <style>
        #signature-pad {
            border: 2px solid #000;
            width: 1000px;
            height: 200px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <span class="d-block pb-2">Firma digital aquí</span>
        <div class="signature mb-2" style="width:70%;height:200px;">
            <canvas id="signature-pad" style="border:1px dashed red;width:70%;height:200px;"></canvas>
        </div>
        <br />
        <button type="button" id="clear">Borrar</button>
        <button type="button" id="save">Guardar Firma</button>
    </form>

    <script>
        document.addEventListener("DOMContentLoaded", function () {
            var canvas = document.getElementById("signature-pad");
            var signaturePad = new SignaturePad(canvas, {
                minWidth: 0.8,
                maxWidth: 2.5,
                velocityFilterWeight: 0.3,
                penColor: "black"
            });

            function resizeCanvas() {
                var ratio = Math.max(window.devicePixelRatio || 1, 1);
                canvas.width = canvas.offsetWidth * ratio;
                canvas.height = canvas.offsetHeight * ratio;
                canvas.getContext("2d").scale(ratio, ratio);
                signaturePad.clear();
            }

            resizeCanvas(); 

            document.getElementById("clear").addEventListener("click", function () {
                signaturePad.clear();
            });

            document.getElementById("save").addEventListener("click", function () {
                if (!signaturePad.isEmpty()) {
                    var signatureData = signaturePad.toDataURL("image/png"); // Convertir a Base64

                    $.ajax({
                        type: "POST",
                        url: "imgfirma.aspx/GuardarFirma",
                        data: JSON.stringify({ imageData: signatureData }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            alert("Firma guardada con éxito: " + response.d);
                        },
                        error: function (xhr, status, error) {
                            console.error(xhr.responseText);
                        }
                    });

                } else {
                    alert("Por favor, firma antes de guardar.");
                }
            });
        });
    </script>
</body>
</html>