<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EscribirPDF.aspx.cs" Inherits="EscribirPDF" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Button ID="Button1" runat="server" Text="Generar PDF" OnClick="Button1_Click" />
            <br />
            <asp:Button ID="btnPAC" runat="server" Text="PAC Sanita" OnClick="btnPAC_Click" />
        </div>
    </form>
</body>
</html>
