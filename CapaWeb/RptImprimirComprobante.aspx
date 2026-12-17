<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RptImprimirComprobante.aspx.cs" Inherits="CapaWeb.RptImprimirComprobante" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <script src="AdminLTE-master/plugins/jquery/jquery.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <%--<div style="display:none">--%>
        <div style="display:none">
            <asp:TextBox ID="txtcodlocal" runat="server"></asp:TextBox>
            <asp:TextBox ID="txtcodocumento" runat="server"></asp:TextBox>
            <asp:TextBox ID="txtnumeroserie" runat="server"></asp:TextBox>
            <asp:TextBox ID="txtnumerocorrelativo" runat="server"></asp:TextBox>
        </div>
        <div>

        </div>
       <div style="text-align:right; width: 560px;">
           <asp:Button ID="btninforme" runat="server" Text="Ver Informe" OnClick="btninforme_Click" />
       </div>
        <div>
        <rsweb:ReportViewer ID="RptImpComprobante" runat="server" Height="766px" Width="779px"></rsweb:ReportViewer>
        
        </div>
       
    </form>
    
      <script src="Scripts/ScriptRptImprimirComprobante.js"></script>

</body>
   
</html>
