<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OcrProcesarPDF.aspx.cs" Inherits="OcrProcesarPDF" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:FileUpload ID="FileUpload1" runat="server" />
        <asp:Button ID="btnUpload" runat="server" Text="Procesar OCR" OnClick="btnUpload_Click" />
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Python OCR" />
        <asp:Button ID="btnOcrPago" runat="server" Text="Procesar OCR Free/Pago" OnClick="btnOcrPago_Click" />
        <br /><br />

        
        <img id="previewImg" style="display: none;" />
        <iframe id="previewPdf" style="display: none;" width="400" height="500"></iframe>
        <br /><br />
        <h3>Texto extraído:</h3>
        <asp:Literal ID="litResult" runat="server" Mode="Encode"></asp:Literal>

    </form>

    <script>
        document.getElementById('<%= FileUpload1.ClientID %>').addEventListener('change', function (event) {
            var file = event.target.files[0];
            if (!file) return;

            if (file.type === "application/pdf") {
                document.getElementById("previewPdf").style.display = "block";
                document.getElementById("previewPdf").src = URL.createObjectURL(file);
                document.getElementById("previewImg").style.display = "none";
            } else if (file.type.startsWith("image/")) {
                document.getElementById("previewImg").style.display = "block";
                document.getElementById("previewPdf").style.display = "none";
                var reader = new FileReader();
                reader.onload = function (e) {
                    document.getElementById("previewImg").src = e.target.result;
                };
                reader.readAsDataURL(file);
            }
        });
    </script>
</body>
</html>
