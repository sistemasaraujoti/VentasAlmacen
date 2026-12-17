<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="SerieCorrelativo.aspx.cs" Inherits="CapaWeb.SerieCorrelativo" %>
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
                            <h3 class="card-title">COMPROBANTES - SERIE Y CORRELATIVO</h3>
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
                                    <button type="button" class="btn btn-block btn-success" id="btnExportExcel" ><i class="icon-excel"></i>&nbsp;&nbsp;EXPORTAR A EXCEL</button>
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                    <div class="col-md-3">
                                        <button type="button" class="btn btn-block btn-primary" id="btnAddSerieCorrelativo" data-toggle="modal" data-target="#modal-default"><i class="icon-anadir"></i>&nbsp;NUEVA SERIE</button>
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
                                           <table id="DTcategorias" class="table table-bordered table-striped">
                                <thead>
                                    <tr>
                                        <th>Cod</th>
                                        <th>Documento</th>
                                        <th>Serie</th>
                                        <th>Correlativo</th>
                                        <th>Estado</th>
                                        <th>F.Reg</th>
                                        <th>F.Mod</th>
                                        <th>Editar</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHolderSerieCorrelativo" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                </tbody>
                                <tfoot>
                                    <tr>
                                        <th>Cod</th>
                                        <th>Documento</th>
                                        <th>Serie</th>
                                        <th>Correlativo</th>
                                        <th>Estado</th>
                                        <th>F.Reg</th>
                                        <th>F.Mod</th>
                                        <th>Editar</th>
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
                           <%-- <button type="submit" class="btn btn-primary">Submit</button>--%>
                        </div>

                    </div>


                </div>
                <!--/.col (left) -->
                <!-- right column -->

                <!--/.col (right) -->
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <%--MODAL AGREGAR SERIECORRELATIVO--%>
    <div class="modal fade" id="modal-default">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Nuevo Comprobante</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                    <div class="form-group">
                        <%--<div class="row" style="display: none">
                            <div class="col-md-12">
                                <asp:TextBox ID="txtcodigocategorianuevo" runat="server"></asp:TextBox>
                            </div>

                        </div>--%>
                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">COMPROBANTE:</label><br />
                                <asp:DropDownList ID="ddltipodocumento" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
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
                                <label for="exampleInputEmail1">SERIE:</label><br />

                                <%--&nbsp;<asp:Label ID="lblcodigocategorianuevo" runat="server" Text="" CssClass="exampleInputEmail1"></asp:Label>--%>
                                <asp:TextBox ID="txtserienuevo" runat="server" class="form-control form-control-sm enteros" placeholder="serie" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>

                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                        <br />

                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">CORRELATIVO:</label><br />

                                <asp:TextBox ID="txtcorrelativo" runat="server" class="form-control form-control-sm enteros" placeholder="correlativo" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>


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
                    
                        
                    </div>
                    <div class="modal-footer justify-content-between">
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Cancelar</button>
                        
                                <asp:Button ID="btnaddSerieCorrelativo" runat="server" Text="Guardar" class="btn btn-primary" OnClick="btnaddSerieCorrelativo_Click"  />
                            

                    </div>
                                </ContentTemplate>
                        </asp:UpdatePanel>
                </div>
                <!-- /.modal-content -->
            </div>
            <!-- /.modal-dialog -->
        </div>
    </div>

    <%--MODAL EDITAR SERIE CORRELATIVO--%>
    <div class="modal fade" id="modal-editar">
      <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Editar Comprobante</h4>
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
                                <asp:TextBox ID="txtserieditarX" runat="server"></asp:TextBox>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">COMPROBANTE:</label><br />
                                <asp:DropDownList ID="ddlcomprobanteditar" runat="server" class="form-control form-control-sm select2" ></asp:DropDownList>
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
                                <label for="exampleInputEmail1">SERIE:</label><br />

                                <%--&nbsp;<asp:Label ID="lblcodigocategorianuevo" runat="server" Text="" CssClass="exampleInputEmail1"></asp:Label>--%>
                                <asp:TextBox ID="txtserieditar" runat="server" class="form-control form-control-sm enteros" placeholder="serie" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>

                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                        <br />

                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">CORRELATIVO:</label><br />

                                <asp:TextBox ID="txtcorrelativoeditar" runat="server" class="form-control form-control-sm enteros" placeholder="correlativo" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>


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
                           <%--     <select id="selectEstado" name="ddlestado" class="form-control form-control-sm select2">
                                    <option value="Z">SELECCIONAR</option>
                                    <option value="A">Activo</option>
                                    <option value="I">Inactivo</option>
                                </select>--%>



                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                    
                        
                    </div>
                    <div class="modal-footer justify-content-between">
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Cancelar</button>
                        
                                <asp:Button ID="btneditar" runat="server" Text="Guardar" class="btn btn-primary" OnClick="btneditar_Click" />
                            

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
    <script src="Scripts/ScriptsSerieCorrelativo.js"></script>
    <script src="Scripts/Alertas/SerieCorrelativo/ScriptAlertSerieCorrelativo.js"></script>
</asp:Content>
