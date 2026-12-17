<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="Almacenes.aspx.cs" Inherits="CapaWeb.Almacenes" %>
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
                            <h3 class="card-title">ALMACEN</h3>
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
                                        <button type="button" class="btn btn-block btn-primary" id="btnAddalmacen" data-toggle="modal" data-target="#modal-default"><i class="icon-anadir"></i>&nbsp;NUEVO ALMACEN</button>
                                    </div>
                                </div>

                            </div>

                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-2"></div>
                                    <div class="col-md-8">
                                    </div>
                                    <div class="col-md-2"></div>
                                </div>
                            </div>

                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-12">
                                           <table id="DTAlmacen" class="table table-bordered table-striped">
                                               <caption style="display:none">
                                              <span style="font-size:medium"><strong> <asp:Label ID="lblalmacenx" runat="server" Text="LISTADO DE ALMACENES"></asp:Label></strong></span>  </caption>
                                <thead>
                                    <tr>
                                        <th>Codigo</th>
                                        <th>Descripcion</th>
                                        <th>Estado</th>
                                        <th>Fecha Registro</th>
                                        <th>Fecha Mod</th>
                                        <th>Usuario</th>
                                         <th  >Editar</th>
                                        <th  >Detalle</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHolderalmacen" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                </tbody>
                                <tfoot>
                                    <tr>
                                        <th>Codigo</th>
                                        <th>Descripcion</th>
                                        <th>Estado</th>
                                        <th>Fecha Registro</th>
                                        <th>Fecha Mod</th>
                                        <th>Usuario</th>
                                        <th  >Editar</th>
                                        <th  >Detalle</th>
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
                                <asp:TextBox ID="txtcodigoalmacennuevo" runat="server"></asp:TextBox>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">CODIGO:</label><br />

                                &nbsp;<asp:Label ID="lblcodigoalmacennuevo" runat="server" Text="" CssClass="exampleInputEmail1"></asp:Label>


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

                                <asp:TextBox ID="txtnombrealmacen" class="form-control form-control-sm" runat="server" placeholder="Nombre" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>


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

                                &nbsp;<asp:Label ID="lblfecharegistroalmacen" runat="server" Text="" CssClass="exampleInputEmail1"></asp:Label>


                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer justify-content-between">
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Cancelar</button>
                        
                                <asp:Button ID="btnaddalmacen" runat="server" Text="Guardar" class="btn btn-primary" OnClick="btnaddalmacen_Click"/>
                            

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
                                <asp:TextBox ID="txtalmaceneditar" runat="server"></asp:TextBox>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">CODIGO:</label><br />

                                &nbsp;<asp:Label ID="lblcodalmaceneditar" runat="server" Text="" CssClass="exampleInputEmail1"></asp:Label>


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

                                <asp:TextBox ID="txtnombrealmaceneditar" class="form-control form-control-sm" runat="server" placeholder="Nombre" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>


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
                        
                                <asp:Button ID="btneditalmacen" runat="server" Text="Guardar" class="btn btn-primary" OnClick="btneditalmacen_Click"  />
                            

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
    <script src="Scripts/ScriptsAlmacen.js"></script>
    <script src="Scripts/Alertas/Almacen/ScriptAlertAlmacen.js"></script>
    <script src="Scripts/exportar/Almacenes/ArchivosAExcel.js"></script>
    <script src="Scripts/exportar/Almacenes/tableToExcel.js"></script>
<%--       <script> para mandar varaibles a la pagina AlmacenDetalles.aspx
       window.onload = function() {
            var getInput = prompt("Escribe algo: ");
            localStorage.setItem("nombre_variable",getInput);
                                    }
   </script>--%>
</asp:Content>
