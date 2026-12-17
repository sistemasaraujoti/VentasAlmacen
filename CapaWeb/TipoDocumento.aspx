<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="TipoDocumento.aspx.cs" Inherits="CapaWeb.TipoDocumento" %>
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
                            <h3 class="card-title">TIPO DE DOCUMENTOS</h3>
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
                                        <button type="button" class="btn btn-block btn-primary" id="btnAddTipoDocumento" data-toggle="modal" data-target="#modal-default"><i class="icon-anadir"></i>&nbsp;NUEV DOCUMENTO</button>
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
                                           <table id="DtTipoDocumento" class="table table-bordered table-striped">
                                <thead>
                                    <tr>
                                        <th>Codigo</th>
                                        <th>Descripcion</th>
                                        <th>Estado</th>
                                        <th>IGV %</th>
                                        <th>Fecha Registro</th>
                                        <th>Fecha Mod</th>
                                        <th>Usuario</th>
                                        <th></th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHolderTipoDocumento" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                </tbody>
                                <tfoot>
                                    <tr>
                                        <th>Codigo</th>
                                        <th>Descripcion</th>
                                        <th>Estado</th>
                                        <th>IGV %</th>
                                        <th>Fecha Registro</th>
                                        <th>Fecha Mod</th>
                                        <th>Usuario</th>
                                        <th></th>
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
    <%--MODAL AGREGAR TIPO DOCUMENTO--%>
    <div class="modal fade" id="modal-default">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Documentos</h4>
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
                              
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">CODIGO:</label><br />

                                <%--&nbsp;<asp:Label ID="lblcodigoTipoDocumentonuevo" runat="server" Text="" CssClass="exampleInputEmail1"></asp:Label>--%>
                              
                                  <asp:TextBox ID="txtcodigoTipoDocumentonuevo" class="form-control form-control-sm" runat="server" placeholder="Codigo" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                        <br />

                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">DOCUMENTO:</label><br />

                                <asp:TextBox ID="txtnombreTipoDocumento" class="form-control form-control-sm" runat="server" placeholder="Documento" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>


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
                        </div><br />
                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">IGV %:</label><br />

                                <asp:TextBox ID="txtigv" pattern="^[0-9]+(,[0-9]+)?$" class="form-control form-control-sm" runat="server" placeholder="Nombre" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>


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

                                &nbsp;<asp:Label ID="lblfecharegistroTipoDocumento" runat="server" Text="" CssClass="exampleInputEmail1"></asp:Label>


                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer justify-content-between">
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Cancelar</button>
                        
                                <asp:Button ID="btnaddTipoDocumento" runat="server" Text="Guardar" class="btn btn-primary" OnClick="btnaddTipoDocumento_Click"  />
                            

                    </div>
                                </ContentTemplate>
                        </asp:UpdatePanel>
                </div>
                <!-- /.modal-content -->
            </div>
            <!-- /.modal-dialog -->
        </div>
    </div>

    <%--MODAL EDITAR TIPO DOCUMENTO--%>
    <div class="modal fade" id="modal-editar">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Editar Tipo Documento</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                    <div class="form-group">
                        
                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">CODIGO:</label><br />

                           <%--     &nbsp;<asp:Label ID="lblcodTipoDocumentoeditar" runat="server" Text="" CssClass="exampleInputEmail1"></asp:Label>--%>
                                <asp:TextBox ID="txtTipoDocumentoeditar" runat="server" class="form-control form-control-sm" placeholder="codigo" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>

                            </div>
                            <div class="col-md-1">
                            </div>
                        </div>
                        <br />

                        <div class="row">
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-10">
                                <label for="exampleInputEmail1">DOCUMENTO:</label><br />

                                <asp:TextBox ID="txtnombreTipoDocumentoeditar" class="form-control form-control-sm" runat="server" placeholder="Nombre" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>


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
                                <label for="exampleInputEmail1">IGV %:</label><br />

                                <asp:TextBox ID="txtigveditar" class="form-control form-control-sm" runat="server" placeholder="igv" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="fteigveditar" runat="server" BehaviorID="fteigveditar" FilterType="Custom, Numbers" TargetControlID="txtigveditar" ValidChars="," />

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
                        
                                <asp:Button ID="btneditTipoDocumento" runat="server" Text="Guardar" class="btn btn-primary" OnClick="btneditTipoDocumento_Click" />
                            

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
    <script src="Scripts/ScriptsTipoDocumento.js"></script>
    <%--<script src="Scripts/Alertas/categorias/ScriptAlertCategorias.js"></script>--%>
    <script src="Scripts/Alertas/TipoDocumento/ScriptAlertTipoDocumento.js"></script>
</asp:Content>
