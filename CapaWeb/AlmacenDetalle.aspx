<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="AlmacenDetalle.aspx.cs" Inherits="CapaWeb.AlmacenDetalle" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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
                            <h3 class="card-title">ALMACEN DETALLE</h3>
                        </div>
                        <!-- /.card-header -->
                        <!-- form start -->

                        <div class="card-body">

                            <div class="form-group">
                               <%-- <div class="row">
                            <div class="col-md-6">
                                <asp:TextBox ID="txtcodigoalmacenX" runat="server" class="form-control form-control-sm"></asp:TextBox>
                                
                            </div>
                                    <div class="col-md-6">
                                        <asp:Label ID="Label1" runat="server" Text="HOLA MUNDO"></asp:Label>
                                    </div>

                        </div>--%>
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
                                        <button type="button" class="btn btn-block btn-primary" id="btnAddalmacendetalle" data-toggle="modal" data-target="#modal-default"><i class="icon-anadir"></i>&nbsp;NUEVO ALMACEN</button>
                                    </div>
                                </div>
                                <div id="cargando" class="row" >
                          <div class="col-md-6"></div>
                          <div class="col-md-6">
                              &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img src="image/loader.gif" /><br />CARGANDO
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
                                        <input id="txtalmacendetallefiltro" type="text" class="form-control form-control-sm" placeholder="Search" AutoComplete="off" onkeyup="Buscar();"/>
                                      <%--<asp:TextBox ID="txt" class="form-control form-control-sm" runat="server" placeholder="Search" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>--%>
                                    </div>
                                </div>
                            </div>

                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-12">
                                           <table id="DtAlmacenDetalle" class="table table-sm">
                                <thead>
                                    <tr>
                                        <th style="display:none">codalmacen</th>
                                        <th style="display:none">codmarca</th>
                                        <th style="display:none">codunidad</th>
                                        <th style="display:none">codcategoria</th>

                                        <th>Codigo</th>
                                        <th>Producto</th>
                                        <th>Marca</th>
                                        <th>U. Medida</th>
                                        <th>Categoria</th>                                       
                                         <th>Present.</th>
                                        <th>Stock</th> 
                                      <%--  <th>Desglosar</th>--%>
                                        <th style="display:none">Compra</th>
                                        <th style="display:none">Venta</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <%--<asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHolderalmacendetalle" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>--%>


                                </tbody>
                                <tfoot>
                                    <tr>
                                        <th style="display:none">codalmacen</th>
                                        <th style="display:none">codmarca</th>
                                        <th style="display:none">codunidad</th>
                                        <th style="display:none">codcategoria</th>

                                        <th>Codigo</th>
                                        <th>Producto</th>
                                        <th>Marca</th>
                                        <th>U. Medida</th>
                                        <th>Categoria</th>                                       
                                         <th>Present.</th>
                                        <th>Stock</th>
                                        <%--<th>Desglosar</th>--%>
                                        <th style="display:none">Compra</th>
                                        <th style="display:none">Venta</th>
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
                            <button type="submit" class="btn btn-primary">Submit</button>
                        </div>

                    </div>


                </div>
                <!--/.col (left) -->
                <!-- right column -->

                <!--/.col (right) -->
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <%--MODAL AGREGAR unidad medida--%>
    <div class="modal fade" id="modal-default">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Almacen</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                    <div class="form-group">
                        <div class="row" style="display: none">
                            <div class="col-md-12">
                                <asp:TextBox ID="txtcodigoalmacendetallenuevo" runat="server"></asp:TextBox>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">CODIGO:</label><br />

                                &nbsp;<asp:Label ID="lblcodigoalmacendetallenuevo" runat="server" Text="" CssClass="exampleInputEmail1"></asp:Label>


                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                        <br />

                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">NOMBRE:</label><br />

                                <asp:TextBox ID="txtnombrealmacendetalle" class="form-control form-control-sm" runat="server" placeholder="Nombre" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>


                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                        <br />


                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">ESTADO:</label><br />
                                <asp:DropDownList ID="ddlestado" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                           <%--     <select id="selectEstado" name="ddlestado" class="form-control form-control-sm select2">
                                    <option value="Z">SELECCIONAR</option>
                                    <option value="A">Activo</option>
                                    <option value="I">Inactivo</option>
                                </select>--%>



                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">FECHA DE REGISTRO:</label><br />

                                &nbsp;<asp:Label ID="lblfecharegistroalmacendetalle" runat="server" Text="" CssClass="exampleInputEmail1"></asp:Label>


                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer justify-content-between">
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Cancelar</button>
                        
                                <asp:Button ID="btnaddalmacendetalle" runat="server" Text="Guardar" class="btn btn-primary" />
                            

                    </div>
                                </ContentTemplate>
                        </asp:UpdatePanel>
                </div>
                <!-- /.modal-content -->
            </div>
            <!-- /.modal-dialog -->
        </div>
    </div>

    <%--MODAL EDITAR CATEGORIA--%>
    <div class="modal fade" id="modal-editar">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Editar Almacen</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                    <div class="form-group">
                        <div class="row" style="display: none">
                            <div class="col-md-12">
                                <asp:TextBox ID="txtalmacendetalleeditar" runat="server"></asp:TextBox>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">CODIGO:</label><br />

                                &nbsp;<asp:Label ID="lblcodalmacendetalleeditar" runat="server" Text="" CssClass="exampleInputEmail1"></asp:Label>


                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                        <br />

                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">NOMBRE:</label><br />

                                <asp:TextBox ID="txtnombrealmacendetalleeditar" class="form-control form-control-sm" runat="server" placeholder="Nombre" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>


                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                        <br />


                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">ESTADO:</label><br />
                                <asp:DropDownList ID="ddlestadoeditar" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                 
                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">FECHA DE REGISTRO:</label><br />

                                &nbsp;<asp:Label ID="lblfecharegistroeditar" runat="server" Text="" CssClass="exampleInputEmail1"></asp:Label>


                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>

                        <br />
                         <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">FECHA DE MODIFICACION:</label><br />

                                &nbsp;<asp:Label ID="lblfechamodificacioneditar" runat="server" Text="" CssClass="exampleInputEmail1"></asp:Label>


                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer justify-content-between">
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Cancelar</button>
                        
                                <asp:Button ID="btneditalmacendetalle" runat="server" Text="Guardar" class="btn btn-primary"   />
                            

                    </div>
                                </ContentTemplate>
                        </asp:UpdatePanel>
                </div>
                <!-- /.modal-content -->
            </div>
            <!-- /.modal-dialog -->
        </div>
    </div>

 

    <script src="Scripts/ScriptsAlmacenDetalle.js"></script>
    <script src="Scripts/Tablas/ScriptsTablaFiltroAlmacenDetalle.js"></script>
 
    <script>
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
        function endRequestHandler() {
            $(".select2").select2({ width: "100%" });
            $(".chzn-container").css({ "width": "95%" });
            $(".chzn-drop").css({ "width": "95%" });
        }
    </script>
   
    
</asp:Content>

