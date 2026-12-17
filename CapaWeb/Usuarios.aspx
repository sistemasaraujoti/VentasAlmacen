<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="CapaWeb.Usuarios" %>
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
                            <h3 class="card-title">USUARIOS </h3>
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
                                        <button type="button" class="btn btn-block btn-primary" id="btnAddUsuarios" data-toggle="modal" data-target="#modal-default"><i class="icon-anadir"></i>&nbsp;NUEVO USUARIO</button>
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
                                    <div class="col-md-9"></div>
                                    <div class="col-md-1">
                                         Search: 
                                    </div>
                                    <div class="col-md-2"> 
                                        <input id="txtusuariofiltro" type="text" class="form-control form-control-sm" placeholder="Search" AutoComplete="off" onkeyup="Buscar();"/>
                                      <%--<asp:TextBox ID="txt" class="form-control form-control-sm" runat="server" placeholder="Search" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>--%>
                                    </div>
                                </div>
                            </div>

                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-12">
                                           <table id="DTusuarios" class="table table-bordered table-striped" >
                                <thead>
                                    <tr>
                                        <th>USUARIO</th>
                                        <th>APELLIDOS</th>
                                        <th>NOMBRES</th>                                        
                                        <th>PERFIL</th>
                                        <th>ESTADO</th>
                                        <th>GENERO</th>
                                        <th style="display:none">CLAVE</th>
                                        <th style="display:none">codperfil</th>
                                        <th>OPCIONES</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHolderUsuarios" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                </tbody>
                                <tfoot>
                                    <tr>
                                        <th>USUARIO</th>
                                        <th>APELLIDOS</th>
                                        <th>NOMBRES</th>                                       
                                        <th>PERFIL</th>
                                        <th>ESTADO</th>
                                        <th>GENERO</th>
                                        <th style="display:none">CLAVE</th>
                                        <th style="display:none">codperfil</th>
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
    <%--MODAL AGREGAR CATEGORIA--%>
    <div class="modal fade" id="modal-default">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Usuarios</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                    <div class="form-group">
                        
                        <div class="row">
                            
                            <div class="col-md-6">
                                <label for="exampleInputEmail1">CODIGO:</label><br />

                                 <asp:TextBox ID="txtcodusuario" class="form-control form-control-sm" runat="server" placeholder="codigo" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>


                            </div>
                            <div class="col-md-6">
                                <label for="exampleInputEmail1">NOMBRES:</label><br />

                                 <asp:TextBox ID="txtnombreusuario" class="form-control form-control-sm" runat="server" placeholder="Nombres" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>

                            </div>
                        </div>
                        <br />

                       


                        <div class="row">
                            <div class="col-md-6">
                                 <label for="exampleInputEmail1">APELLIDOS:</label><br />

                                 <asp:TextBox ID="txtapellidosusuario" class="form-control form-control-sm" runat="server" placeholder="Apellidos" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>

                            </div>
                            <div class="col-md-6">
                                <label for="exampleInputEmail1">ESTADO:</label><br />
                                <asp:DropDownList ID="ddlestado" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                        
                            </div>
                            
                        </div>
                        <br />
                        <div class="row">
                           
                            <div class="col-md-6">
                               <label for="exampleInputEmail1">PERFIL:</label><br />
                                <asp:DropDownList ID="ddlperfil" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>


                            </div>
                            <div class="col-md-6">
                                 <label for="exampleInputEmail1">GENERO:</label><br />
                                <asp:DropDownList ID="ddlgenero" runat="server" class="form-control form-control-sm select2">
                                    <asp:ListItem Value="0">SELECCIONAR</asp:ListItem>
                                    <asp:ListItem Value="M">MASCULINO</asp:ListItem>
                                    <asp:ListItem Value="F">FEMENINO</asp:ListItem>
                                 </asp:DropDownList>
                            </div>
                        </div><br />
                        <div class="row">
                             <div class="col-md-6">
                                 <label for="exampleInputEmail1">CLAVE:</label><br />

                                 <asp:TextBox ID="txtclaveusuario" class="form-control form-control-sm" runat="server" placeholder="clave" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>

                            </div>
                            <div class="col-md-6">
                               
                        
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer justify-content-between">
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Cancelar</button>
                        
                                <asp:Button ID="btnaddusuario" runat="server" Text="Guardar" class="btn btn-primary" OnClick="btnaddusuario_Click"  />
                            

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
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Editar Usuarios</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                    <div class="form-group">
                        
                        <div class="row">
                            
                            <div class="col-md-6">
                                <label for="exampleInputEmail1">CODIGO:</label><br />

                                 <asp:TextBox ID="txtcodusuarioeditar" class="form-control form-control-sm" runat="server" placeholder="codigo" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>


                            </div>
                            <div class="col-md-6">
                                <label for="exampleInputEmail1">NOMBRES:</label><br />

                                 <asp:TextBox ID="txtnombreusuarioeditar" class="form-control form-control-sm" runat="server" placeholder="Nombres" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>

                            </div>
                        </div>
                        <br />

                       


                        <div class="row">
                            <div class="col-md-6">
                                 <label for="exampleInputEmail1">APELLIDOS:</label><br />

                                 <asp:TextBox ID="txtapellidosusuarioeditar" class="form-control form-control-sm" runat="server" placeholder="Apellidos" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>

                            </div>
                            <div class="col-md-6">
                                <label for="exampleInputEmail1">ESTADO:</label><br />
                                <asp:DropDownList ID="ddlestadoeditar" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                        
                            </div>
                            
                        </div>
                        <br />
                        <div class="row">
                           
                            <div class="col-md-6">
                               <label for="exampleInputEmail1">PERFIL:</label><br />
                                <asp:DropDownList ID="ddlperfileditar" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>


                            </div>
                            <div class="col-md-6">
                                 <label for="exampleInputEmail1">GENERO:</label><br />
                               <%-- <asp:DropDownList ID="ddlgeneroeditar" runat="server" class="form-control form-control-sm select2">
                                   
                                 </asp:DropDownList>--%>
                                <asp:DropDownList ID="ddlgeneroeditar" runat="server" class="form-control form-control-sm select2">
                                    <asp:ListItem Value="0">SELECCIONAR</asp:ListItem>
                                    <asp:ListItem Value="M">MASCULINO</asp:ListItem>
                                    <asp:ListItem Value="F">FEMENINO</asp:ListItem>
                                 </asp:DropDownList>
                            </div>
                        </div><br />
                        <div class="row">
                             <div class="col-md-6">
                                 <label for="exampleInputEmail1">CLAVE:</label><br />

                                 <asp:TextBox ID="txtclaveusuarioeditar" class="form-control form-control-sm" runat="server" placeholder="clave" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>

                            </div>
                            <div class="col-md-6">
                               
                        
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer justify-content-between">
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Cancelar</button>
                        
                                <asp:Button ID="btnusuarioeditar" runat="server" Text="Guardar" class="btn btn-primary" OnClick="btnusuarioeditar_Click"  />
                            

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
    <%--<script src="Scripts/ScriptsCategorias.js"></script>--%>
    <script src="Scripts/ScriptsUsuarios.js"></script>
    <%--<script src="Scripts/Alertas/categorias/ScriptAlertCategorias.js"></script>--%>
    <script src="Scripts/Alertas/usuarios/ScriptAlertUsuarios.js"></script>
    <script src="Scripts/Tablas/ScriptTablaFiltroUsuarios.js"></script>
    
</asp:Content>
