<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="CapaWeb.Inicio" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
              <div class="content-header">
      <div class="container-fluid">
        <div class="row mb-2">
          <div class="col-sm-6" >
            <h1 class="m-0 text-dark">SISTEMA DE VENTAS VR.1</h1>
          </div><!-- /.col -->
          <div class="col-sm-6">
            <%--<ol class="breadcrumb float-sm-right">
              <li class="breadcrumb-item"><a href="#">Inicio</a></li>
              <li class="breadcrumb-item active">Dashboard v2</li>
            </ol>--%>
          </div><!-- /.col -->
        </div><!-- /.row -->

         

      </div><!-- /.container-fluid -->
    </div>
             <div class="row">
          <div class="col-12 col-sm-6 col-md-3">
            <div class="info-box">
              <span class="info-box-icon bg-info elevation-1"><i class="icon-compras"></i></span>

              <div class="info-box-content">
                <span class="info-box-text">COMPRAS DEL MES</span>
                <span class="info-box-number">
                    <asp:Label ID="lblcompras" runat="server" Text=""></asp:Label>
                  <small></small>
                </span>
              </div>
              <!-- /.info-box-content -->
            </div>
            <!-- /.info-box -->
          </div>
          <!-- /.col -->
          <div class="col-12 col-sm-6 col-md-3">
            <div class="info-box mb-3">
              <span class="info-box-icon bg-success elevation-1"><i class="icon-ventas"></i></span>
                <%--info-box-icon bg-success elevation-1--%>
              <div class="info-box-content">
                <span class="info-box-text">
                    VENTAS DEL MES
                </span>
                <span class="info-box-number"><asp:Label ID="lblventas" runat="server" Text=""></asp:Label></span>
              </div>
              <!-- /.info-box-content -->
            </div>
            <!-- /.info-box -->
          </div>
          <!-- /.col -->

          <!-- fix for small devices only -->
          <div class="clearfix hidden-md-up"></div>

          <div class="col-12 col-sm-6 col-md-3">
            <div class="info-box mb-3">
              <span class="info-box-icon bg-danger elevation-1"><i class="icon-misfinanzas"></i></span>

              <div class="info-box-content">
                <span class="info-box-text"># Comprobante de Ventas</span>
                <span class="info-box-number">
                    <asp:Label ID="lblventasx" runat="server" Text=""></asp:Label>

                </span>
              </div>
              <!-- /.info-box-content -->
            </div>
            <!-- /.info-box -->
          </div>
          <!-- /.col -->
          <div class="col-12 col-sm-6 col-md-3">
            <div class="info-box mb-3">
              <span class="info-box-icon bg-warning elevation-1"><i class="icon-misfinanzas"></i></span>

              <div class="info-box-content">
                <span class="info-box-text"># Comprobante de Compras</span>
                <span class="info-box-number">

                    <asp:Label ID="lblcomprasx" runat="server" Text=""></asp:Label>

                </span>
              </div>
              <!-- /.info-box-content -->
            </div>
            <!-- /.info-box -->
          </div>
          <!-- /.col -->
        </div>

            <div class="row">
                <!-- left column -->
                <div class="col-md-12">
                    <!-- general form elements -->                   
            <div class="card card-orange">
              <div class="card-header">
                <h3 class="card-title"><div style="color:white">RESUMEN DE COMPRAS DEL AÑO <span id="anio"></span> </div> </h3>

              
              </div>
              <!-- /.card-header -->
              <div class="card-body p-0">
                <table class="table" id="tablex">
                  <thead>
                    <tr>
                      <th style="width: 10px">AÑO</th>
                      <th style="width: 10px">MES</th>
                      <th style="width: 10px">TOTAL</th>
                      <th style="width: 10px">PORCENTAJE</th>
                        <th style="width: 300px">BARRA PROGRESO DE COMPRAS MENSUALES</th>
                    </tr>
                  </thead>
                  <tbody>
                    <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
                            
                  </tbody>
                </table>
              </div>
              <!-- /.card-body -->
            </div>
            <!-- /.card -->
                </div>
                <!--/.col (left) -->
                <!-- right column -->

                <!--/.col (right) -->
            </div>
           <%-- /////////////////////BARRA DE VENTAS DASHBOARD///////////////////--%>

            <div class="row">
                <!-- left column -->
                <div class="col-md-12">
                    <!-- general form elements -->                   
            <div class="card card-cyan">
              <div class="card-header">
                <h3 class="card-title"><div style="color:white">RESUMEN DE VENTAS DEL AÑO <span id="anioV"></span> </div> </h3>

              
              </div>
              <!-- /.card-header -->
              <div class="card-body p-0">
                <table class="table" id="tablexv">
                  <thead>
                    <tr>
                      <th style="width: 10px">AÑO</th>
                      <th style="width: 10px">MES</th>
                      <th style="width: 10px">TOTAL</th>
                      <th style="width: 10px">PORCENTAJE</th>
                        <th style="width: 300px">BARRA PROGRESO DE VENTAS MENSUALES</th>
                    </tr>
                  </thead>
                  <tbody>
                    <asp:PlaceHolder ID="PlaceHolder2" runat="server"></asp:PlaceHolder>
                            
                  </tbody>
                </table>
              </div>
              <!-- /.card-body -->
            </div>
            <!-- /.card -->
                </div>
                <!--/.col (left) -->
                <!-- right column -->

                <!--/.col (right) -->
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
   
    <script>
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
        function endRequestHandler() {
            $(".select2").select2({ width: "100%" });
            $(".chzn-container").css({ "width": "95%" });
            $(".chzn-drop").css({ "width": "95%" });
        }
    </script>
    <script src="Scripts/ScriptsInicio.js"></script>
   <%--  <script src="Scripts/Alertas/categorias/ScriptAlertCategorias.js"></script>--%>
</asp:Content>
