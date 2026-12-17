<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="Producto.aspx.cs" Inherits="CapaWeb.Producto" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--	<style>
	.col1 {display: none; }
.col2 {display: none; }
.col3 {display: none; }
	</style>--%>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <br />
            <div class="row">
                <!-- left column -->
                <div class="col-md-12">
                    <!-- general form elements -->
                    <div class="card card-primary">
                        <div class="card-header">
                            <h3 class="card-title">PRODUCTOS</h3>
                        </div>
                        <!-- /.card-header -->
                        <!-- form start -->

                        <div class="card-body">

                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-3">
                                        <%-- <label for="exampleInputEmail1">Tipo Documento</label>--%>
                                        <%--<input type="email" class="form-control form-control-sm" id="exampleInputEmail1" placeholder="Enter email">--%>
                                        <%--<asp:DropDownList ID="ddltipodocumento" runat="server" class="form-control form-control-sm select2" style="width: 100%;"  ></asp:DropDownList>--%>
                                    <button type="button" class="btn btn-block btn-success" id="btnTableToExcel" ><i class="icon-excel"></i>&nbsp;&nbsp;EXPORTAR A EXCEL</button>
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                    <div class="col-md-3">
                                        <button type="button" class="btn btn-block btn-primary" id="btnAddProductos" data-toggle="modal" data-target="#modal-lg"><i class="icon-anadir"></i>&nbsp;NUEVO PRODUCTO</button>
                                    </div>
                                </div>

                            </div>

                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-9"></div>
                                    <div class="col-md-1">
                                         Search: 
                                    </div>
                                    <div class="col-md-2"> 
                                        <input id="txtproductofiltro" type="text" class="form-control form-control-sm" placeholder="Search" AutoComplete="off" onkeyup="Buscar();"/>
                                      <%--<asp:TextBox ID="txt" class="form-control form-control-sm" runat="server" placeholder="Search" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>--%>
                                    </div>
                                </div>
                            </div>

                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-12">
                                         <table id="DTproductos" class="table table-bordered table-striped">
                                       
                                <thead>
                                    <tr>
                                       <th>Cod</th>                                        
                                        <th>Producto</th>
                                        <th>Marca</th>
                                        <th>Present</th>
                                        <th>Est</th>
                                        <th>Uni</th>
                                        <th>Peso</th>
                                        <th>S. Min</th>
                                        <th>S. Max</th>
                                        <th>P. Comp</th>
                                        <th>P. Vent</th>
                                       <th style='display: none;'>codbarras</th>
                                        <th style='display: none;'>codmarca</th>
                                        <th style='display: none;'>codcategoria</th>
                                        <th style='display: none;'>codunidad</th>
                                        <th style='display: none;'>codlocal</th>
                                        <th style='display: none;'>xfecmod</th>
                                        
                                         <th colspan="2" >Opciones</th>
                                       <%-- <th></th>--%>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHolderProductos" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                </tbody>
                                <tfoot>
                                    <tr>
                                        <th>Cod</th>
                                        
                                        <th>Producto</th>
                                        <th>Marca</th>
                                        <th>Present</th>
                                        <th>Est</th>
                                        <th>Uni</th>
                                        <th>Peso</th>
                                        <th>S. Min</th>
                                        <th>S. Max</th>
                                        <th>P. Comp</th>
                                        <th>P. Vent</th>
                                        <th style='display: none;'>codbarras</th>
                                        <th style='display: none;'>codmarca</th>
                                        <th style='display: none;'>codcategoria</th>
                                        <th style='display: none;'>codunidad</th>
                                        <th style='display: none;'>codlocal</th>
                                        <th style='display: none;'>xfecmod</th>
                                         <th colspan="2" >Opciones</th>
                                      <%-- <th></th>--%>
                                    </tr>
                                </tfoot>
                            </table>
                                    </div>
                                </div>
                                <%--TABLA PARA DESCARGAR--%>
                                <div class="row" style="display:none">
                                    <div class="col-md-12" >
                                         <table id="DTproductos2" class="table table-bordered table-striped">
                                       <caption style="display:none">
                                              <span style="font-size:medium"><strong> <asp:Label ID="lblprodx" runat="server" Text="LISTADO DE PRODUCTOS"></asp:Label></strong></span>  </caption>
                                <thead>
                                    <tr>
                                       <th>Cod</th>                                        
                                        <th>Producto</th>
                                        <th>Marca</th>
                                        <th>Present</th>
                                        <th>Est</th>
                                        <th>Uni</th>
                                        <th>Peso</th>
                                        <th>S. Min</th>
                                        <th>S. Max</th>
                                        <th>P. Comp</th>
                                        <th>P. Vent</th>
                                       
                                        
                                       <%-- <th></th>--%>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHolderProductos2" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                </tbody>
                                <tfoot>
                                    <tr>
                                        <th>Cod</th>
                                        
                                        <th>Producto</th>
                                        <th>Marca</th>
                                        <th>Present</th>
                                        <th>Est</th>
                                        <th>Uni</th>
                                        <th>Peso</th>
                                        <th>S. Min</th>
                                        <th>S. Max</th>
                                        <th>P. Comp</th>
                                        <th>P. Vent</th>
                                        
                                        
                                      <%-- <th></th>--%>
                                    </tr>
                                </tfoot>
                            </table>
                                    </div>
                                </div>
                            </div>



                            <%--<div class="form-check">
                    <input type="checkbox" class="form-check-input" id="exampleCheck1">
                    <label class="form-check-label" for="exampleCheck1">Check me out</label>
                  </div>--%>
                        </div>
                        <!-- /.card-body -->

                        <div class="card-footer">
                            <%--<button type="submit" class="btn btn-primary">Submit</button>--%>
                        </div>

                    </div>


                </div>
                <!--/.col (left) -->
                <!-- right column -->

                <!--/.col (right) -->
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <%--MODAL AGREGAR PRODUCTO--%>
         <div class="modal fade" id="modal-lg">
        <div class="modal-dialog modal-lg">
          <div class="modal-content">
            <div class="modal-header">
              <h4 class="modal-title">Nuevo Producto</h4>
              <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                <span aria-hidden="true">&times;</span>
              </button>
            </div>
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
            <div class="modal-body">
             <div class="form-group">
                 <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">NOMBRE DE PRODUCTO:</label><br />

                                <asp:TextBox ID="txtnombreproducto" class="form-control form-control-sm" runat="server" placeholder="Nombre (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">CONCENTRACION:</label><br />

                                <asp:TextBox ID="txtconcentracionproducto" class="form-control form-control-sm" runat="server" placeholder="Concentracion (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div><br />
                  <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">CODIGO DE BARRAS (OPCIONAL):</label><br />

                                <asp:TextBox ID="txtcodbarrasproducto" class="form-control form-control-sm enteros" runat="server" placeholder="Codigo" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">ESTADO: (OBLIGATORIO)</label><br />

                                <asp:DropDownList ID="ddlestado" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                            </div>
                 </div><br />
                 <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">CATEGORIA: (OBLIGATORIO)</label><br />

                                 <asp:DropDownList ID="ddlcategoria" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">MARCA: (OBLIGATORIO)</label><br />

                                <asp:DropDownList ID="ddlmarca" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                            </div>
                 </div><br />
                 <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">TIPO DE UNIDAD: (OBLIGATORIO)</label><br />

                                 <asp:DropDownList ID="ddlunidadmedida" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">UNIDADES:</label><br />

                                <asp:TextBox ID="txtunidadesproducto" class="form-control form-control-sm enteros" runat="server" placeholder="Unidades (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div><br />
                 <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">PRECIO COMPRA:</label><br />
                           <asp:TextBox ID="txtpreciocompra" pattern="^[0-9]+(,[0-9]+)?$" class="form-control form-control-sm" runat="server" placeholder="0,00 (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);" ></asp:TextBox>
                                
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">PRECIO VENTA:</label><br />
                          <asp:TextBox ID="txtprecioventa" pattern="^[0-9]+(,[0-9]+)?$" class="form-control form-control-sm" runat="server" placeholder="0,00 (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                              
                            </div>
                 </div><br />
                 <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">STOCK MINIMO:</label><br />

                                <asp:TextBox ID="txtstockminimo" class="form-control form-control-sm enteros" runat="server" placeholder="Stock Min (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">STOCK MAXIMO:</label><br />

                                <asp:TextBox ID="txtstockmaximo" class="form-control form-control-sm enteros" runat="server" placeholder="Stock Max (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div>

             </div>
            </div>
      
                <div class="modal-footer justify-content-between">
              <button type="button" class="btn btn-danger" data-dismiss="modal">Cancelar</button>
              <%--<button type="button" class="btn btn-primary">Save changes</button>--%>
                <asp:Button ID="btnguardarproducto" runat="server" Text="Guardar Producto" class="btn btn-primary" OnClick="btnguardarproducto_Click"/>
            </div>
            </ContentTemplate>
        </asp:UpdatePanel>
            
          </div>
          <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
      </div>

    <%--MODAL EDITAR PRODUCTO--%>
    <div class="modal fade" id="modal-editar">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Editar Producto</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                    <div class="form-group">
                        
                         <div class="row" style="display:none">
                     <div class="col-md-6">
                         
                                <asp:TextBox ID="txtcodproductoeditar" class="form-control form-control-sm" runat="server" placeholder="Nombre (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      
                 </div>

                          <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">NOMBRE DE PRODUCTO:</label><br />

                                <asp:TextBox ID="txtnombreproductoEditar" class="form-control form-control-sm" runat="server" placeholder="Nombre (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">CONCENTRACION:</label><br />

                                <asp:TextBox ID="txtconcentracionproductoEditar" class="form-control form-control-sm" runat="server" placeholder="Concentracion (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div><br />
                        <div class="row">
                     <div class="col-md-6">
                           <label for="exampleInputEmail1">ESTADO: (OBLIGATORIO)</label><br />

                                <asp:DropDownList ID="ddlestadoEditar" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                            </div>
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">CATEGORIA: (OBLIGATORIO)</label><br />

                                 <asp:DropDownList ID="ddlcategoriaEditar" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                            </div>
                 </div><br />
                        <div class="row">
                     <div class="col-md-6">
                           <label for="exampleInputEmail1">MARCA: (OBLIGATORIO)</label><br />

                                <asp:DropDownList ID="ddlmarcaEditar" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                            </div>
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">TIPO DE UNIDAD: (OBLIGATORIO)</label><br />

                                 <asp:DropDownList ID="ddlunidadmedidaEditar" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                            </div>
                 </div><br />
                         <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">PRECIO COMPRA:</label><br />
                           <asp:TextBox ID="txtpreciocompraEditar" pattern="^[0-9]+(,[0-9]+)?$" class="form-control form-control-sm" runat="server" placeholder="0,00 (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);" ></asp:TextBox>
                               <%--    <asp:TextBox ID="txtpreciocompraEditar" class="form-control form-control-sm" runat="server" placeholder="0,00 (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);" ></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegexCompra" runat="server" ValidationExpression="((\d+)((\,\d{1,2})?))$" ErrorMessage="Ingrese un monto decimal" ForeColor="Red"  ControlToValidate="txtpreciocompraEditar" />--%>

                     </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">PRECIO VENTA:</label><br />
                          <asp:TextBox ID="txtprecioventaEditar" pattern="^[0-9]+(,[0-9]+)?$" class="form-control form-control-sm" runat="server" placeholder="0,00 (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                             <%--    <asp:TextBox ID="txtprecioventaEditar"  class="form-control form-control-sm" runat="server" placeholder="0,00 (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);" ></asp:TextBox>
                               <asp:RegularExpressionValidator ID="RegexVenta" runat="server" ValidationExpression="((\d+)((\,\d{1,2})?))$" ErrorMessage="Ingrese un monto decimal" ForeColor="Red"  ControlToValidate="txtprecioventaEditar" />  --%>    
                      </div>
                 </div><br />
                 <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">STOCK MINIMO:</label><br />

                                <asp:TextBox ID="txtstockminimoEditar" class="form-control form-control-sm enteros" runat="server" placeholder="Stock Min (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">STOCK MAXIMO:</label><br />

                                <asp:TextBox ID="txtstockmaximoEditar" class="form-control form-control-sm enteros" runat="server" placeholder="Stock Max (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div><br />
                        <div class="row">
                     <div class="col-md-6">
                           <label for="exampleInputEmail1">UNIDADES:</label><br />

                                <asp:TextBox ID="txtunidadesproductoEditar" class="form-control form-control-sm enteros" runat="server" placeholder="Unidades (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6" >
                           <label for="exampleInputEmail1">CODIGO DE BARRAS:</label><br />
                           <asp:TextBox ID="txtcodbarraseditar" class="form-control form-control-sm enteros" runat="server" placeholder="Codigo de Barras" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div><br />
                    </div>
                    <div class="modal-footer justify-content-between">
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Cerrar</button>
                        
                                <asp:Button ID="btneditproducto" runat="server" Text="Guardar" class="btn btn-primary" OnClick="btneditproducto_Click"  />
                            

                    </div>
                                </ContentTemplate>
                        </asp:UpdatePanel>
                </div>
                <!-- /.modal-content -->
            </div>
            <!-- /.modal-dialog -->
        </div>
    </div>
    <%--MODAL MOSTRAR CODIGO DE BARRAS--%>
    <div class="modal fade" id="modal-codbarras">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Codigo de Barras</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                    <div class="form-group">
                        <div class="row">
                             <div class="col-md-3"></div>
                            <div class="col-md-6" id="ImprBarras">
                                <canvas id="CodiBarras"></canvas>

                            </div>
                            <div class="col-md-3"></div>
                        </div><br />
                      <div class="row">
                          <div class="col-md-4"></div>
                            <div class="col-md-4">
                                <button type="button" onclick='printCanvas();' class="btn btn-block btn-success"><i class="icon-print"></i>&nbsp;&nbsp;Imprimir</button>
                              
                            </div>
                            <div class="col-md-4"></div>
                      </div>
                    </div>
                    <div class="modal-footer justify-content-between">
                       <%-- <button style="display:none;" type="button" class="btn btn-danger" data-dismiss="modal">Cerrar</button>--%>
                        <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
                                <asp:Button ID="Button1" runat="server" Text="Salir" class="btn btn-danger" data-dismiss="modal" />
                            

                    </div>
                                </ContentTemplate>
                        </asp:UpdatePanel>
                </div>
                <!-- /.modal-content -->
            </div>
            <!-- /.modal-dialog -->
        </div>
    </div>


    <script>
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
        function endRequestHandler() {
            $(".select2").select2({ width: "100%" });
            $(".chzn-container").css({ "width": "95%" });
            $(".chzn-drop").css({ "width": "95%" });
        }
    </script>
    <script src="Scripts/ScriptsProducto.js"></script>
    <script src="Scripts/Alertas/productos/ScriptAlertProductos.js"></script>
     <script src="Scripts/ScriptOperacionesFrontEnd.js"></script>
    <script src="Scripts/Tablas/ScriptsTablaFiltroProductos.js"></script>
    <script src="Scripts/ScriptImprimir/ScriptsImprimirCodigoBarras.js"></script>

    <script src="Scripts/exportar/producto/ArchivosAExcel.js"></script>
    <script src="Scripts/exportar/producto/tableToExcel.js"></script>
</asp:Content>
