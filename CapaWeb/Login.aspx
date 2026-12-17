<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CapaWeb.Login" %>

<!DOCTYPE html>
<html lang="en" >
<head>
  <meta charset="UTF-8">
  <title>SISTEMA DE VENTAS</title>
  <link href="dist/reset.min.css" rel="stylesheet" />
<link href="dist/css.css" rel="stylesheet" />
<link href="dist/font-awesome.min.css" rel="stylesheet" />
   <%-- <link rel="stylesheet" href="dist/style.css">--%>
<link href="dist/style.css" rel="stylesheet" />
<link href="dist/bootstrap-chosen.css" rel="stylesheet" />
</head>
<body>
<!-- partial:index.partial.html -->
<!-- Form Mixin-->
<!-- Input Mixin-->
<!-- Button Mixin-->
<!-- Pen Title-->
<br /><br /><br /><br />
<!-- Form Module-->
<div class="module form-module">
  <div class="toggle"><%--<i class="fa fa-times fa-pencil"></i>--%>
    <%--<div class="tooltip">Click Me</div>--%>
  </div>
  <div class="form">
      <img src="image/logogato.jpg" width="250px" height="150px" />
    <form id="form1" runat="server">
        <h2>Ingreso Al Sistema</h2>
      <%--<input type="text" placeholder="Username"/>--%>
<asp:TextBox ID="txtusuario" runat="server" placeholder="Usuario" AutoComplete="off"></asp:TextBox>
      <asp:TextBox ID="txtpassword" runat="server" placeholder="Clave" TextMode="Password"></asp:TextBox>
<asp:DropDownList ID="ddllocal" runat="server" class="chosen-select input-sm"></asp:DropDownList>
        <br /><br />
        <asp:DropDownList ID="ddlperfil" runat="server" class="chosen-select input-sm"></asp:DropDownList>
        <br /><br /><br /><br /><br />
      <%--<button>Loginx</button>--%>
<asp:Button ID="btnaceptar" runat="server" Text="Aceptar" BackColor="#33B5E5" ForeColor="white" OnClick="btnaceptar_Click" />
    </form>
  </div>

<%--  <div class="cta"><a href="#">¿Olvidaste tu contraseña?</a></div>--%>
</div>
<!-- partial -->
  <script src="dist/jqueryx.min.js"></script>
<script src="dist/vLmRVp.js"></script>
    <script src="dist/script.js"></script>

<script src="dist/main.js"></script>
<script src="dist/chosen.jquery.js"></script>
<script src="dist/chosen-active.js"></script>
    	    <script>
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
    function endRequestHandler() {
        $(".chosen-select").select2({ width: "100%" });
        $(".chzn-container").css({ "width": "95%" });
        $(".chzn-drop").css({ "width": "95%" });
    }
</script>
</body>
</html>
