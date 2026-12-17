<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="Proveedores.aspx.cs" Inherits="CapaWeb.Proveedores" %>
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
                            <h3 class="card-title">PROVEEDORES</h3>
                        </div>
                        <!-- /.card-header -->
                        <!-- form start -->

                        <div class="card-body">

                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-3">
                                   
                                    <button type="button" class="btn btn-block btn-success" id="btnTableToExcel" ><i class="icon-excel"></i>&nbsp;&nbsp;EXPORTAR A EXCEL</button>
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                    <div class="col-md-3">
                                        <button type="button" class="btn btn-block btn-primary" id="btnAddProveedores" data-toggle="modal" data-target="#modal-default"><i class="icon-anadir"></i>&nbsp;NUEVO PROVEEDOR</button>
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
                                        <input id="txtproveedoresfiltro" type="text" class="form-control form-control-sm" placeholder="Search" AutoComplete="off" onkeyup="Buscar();"/>
                                      <%--<asp:TextBox ID="txt" class="form-control form-control-sm" runat="server" placeholder="Search" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>--%>
                                    </div>
                                </div>
                            </div>
                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-12">
                                           <table id="DTproveedores" class="table table-bordered table-striped">
                                               <caption style="display:none">
                                              <span style="font-size:medium"><strong> <asp:Label ID="lblprovex" runat="server" Text="LISTADO DE PROVEEDORES"></asp:Label></strong></span>  </caption>
                                <thead>
                                    <tr>
                                        <th >Ruc</th>
                                        <th>R. Social</th>
                                        <th>Estado</th>
                                        <th>Telefono</th>
                                        <th>Email</th>
                                        <th>T. Persona</th>
                                        <th style='display:none'>Direccion</th>
                                        <th style='display:none'>paterno</th>
                                        <th style='display:none'>materno</th>
                                        <th style='display:none'>nombres</th>
                                        <th style='display:none'>codpersona</th>
                                        <th>Opciones</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHolderProveedores" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                </tbody>
                                <tfoot>
                                    <tr>
                                         <th >Ruc</th>
                                        <th>R. Social</th>
                                        <th>F. Reg</th>
                                        <th>Telefono</th>
                                        <th>Email</th>
                                        <th>T. Persona</th>
                                        <th style='display:none'>Direccion</th>
                                        <th style='display:none'>paterno</th>
                                        <th style='display:none'>materno</th>
                                        <th style='display:none'>nombres</th>
                                        <th style='display:none'>codpersona</th>
                                        <th>Opciones</th>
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
    <%--MODAL AGREGAR PROVEEDORES--%>
    <div class="modal fade" id="modal-default">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Proveedores</h4>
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
                          <label for="exampleInputEmail1">RAZON SOCIAL:</label><br />

                                <asp:TextBox ID="txtnombrerazonsocial" class="form-control form-control-sm" runat="server" placeholder="Nombre (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">RUC:</label><br />

                                <asp:TextBox ID="txtrucproveedores" class="form-control form-control-sm" runat="server" placeholder="Ruc (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div><br />
                       
                         <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">DIRECCION:</label><br />

                                <asp:TextBox ID="txtdireccionproveedores" class="form-control form-control-sm" runat="server" placeholder="Direccion" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">TELEFONO:</label><br />

                                <asp:TextBox ID="txtelefonoproveedores" class="form-control form-control-sm" runat="server" placeholder="Telefono" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div><br />
                        <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">PATERNO:</label><br />

                                <asp:TextBox ID="txtpaternoproveedores" class="form-control form-control-sm" runat="server" placeholder="Paterno" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">MATERNO:</label><br />

                                <asp:TextBox ID="txtmaternoproveedores" class="form-control form-control-sm" runat="server" placeholder="Materno" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div><br />

                        <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">NOMBRE:</label><br />

                                <asp:TextBox ID="txtnompreproveedor" class="form-control form-control-sm" runat="server" placeholder="Nombre" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">CORREO:</label><br />

                                <asp:TextBox ID="txtcorreoproveedores" class="form-control form-control-sm" runat="server" placeholder="Correo" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div><br />
                 <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">TIPO PERSONA: (OBLIGATORIO)</label><br />

                                <asp:DropDownList ID="ddltipopersona" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                            </div>
                      <div class="col-md-6">
                          
                            </div>
                 </div>
                    </div>
                    
                             
                </div>
                <div class="modal-footer justify-content-between" >
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Cancelar</button>
                        
                                <asp:Button ID="btnguardarproveedores" runat="server" Text="Guardar" class="btn btn-primary" OnClick="btnguardarproveedores_Click"  />
                            

                    </div>
               </ContentTemplate>
                        </asp:UpdatePanel>
                <!-- /.modal-content -->
            </div>
            <!-- /.modal-dialog -->
        </div>
    </div>

    <%--MODAL EDITAR PROVEEDOR--%>
    <div class="modal fade" id="modal-default-editar">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Editar Proveedores</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                <div class="modal-body">
                    
                    <div class="form-group">
                               <div class="row" style="display:none">
                     <div class="col-md-6">
                         
                                <asp:TextBox ID="txtcodproveedorEditar" class="form-control form-control-sm" runat="server" placeholder="Nombre (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      
                 </div>

                        <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">RAZON SOCIAL:</label><br />

                                <asp:TextBox ID="txtnombrerazonsocialEditar" class="form-control form-control-sm" runat="server" placeholder="Nombre (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">RUC:</label><br />

                                <asp:TextBox ID="txtrucproveedoresEditar" class="form-control form-control-sm" runat="server" placeholder="Ruc (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div><br />
                       
                         <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">DIRECCION:</label><br />

                                <asp:TextBox ID="txtdireccionproveedoresEditar" class="form-control form-control-sm" runat="server" placeholder="Direccion" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">TELEFONO:</label><br />

                                <asp:TextBox ID="txtelefonoproveedoresEditar" class="form-control form-control-sm" runat="server" placeholder="Telefono" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div><br />
                        <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">PATERNO:</label><br />

                                <asp:TextBox ID="txtpaternoproveedoresEditar" class="form-control form-control-sm" runat="server" placeholder="Paterno" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">MATERNO:</label><br />

                                <asp:TextBox ID="txtmaternoproveedoresEditar" class="form-control form-control-sm" runat="server" placeholder="Materno" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div><br />

                        <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">NOMBRE:</label><br />

                                <asp:TextBox ID="txtnompreproveedorEditar" class="form-control form-control-sm" runat="server" placeholder="Nombre" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">CORREO:</label><br />

                                <asp:TextBox ID="txtcorreoproveedoresEditar" class="form-control form-control-sm" runat="server" placeholder="Correo" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div><br />
                 <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">TIPO PERSONA: (OBLIGATORIO)</label><br />

                                <asp:DropDownList ID="ddltipopersonaEditar" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                            </div>
                      <div class="col-md-6">
                          
                            </div>
                 </div>
                    </div>
                    
                             
                </div>
                <div class="modal-footer justify-content-between">
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Cancelar</button>
                        
                                <asp:Button ID="btnproveedoresEditar" runat="server" Text="Guardar Cambios" class="btn btn-primary" OnClick="btnproveedoresEditar_Click"/>
                            

                    </div>
               </ContentTemplate>
                        </asp:UpdatePanel>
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
  
    <script src="Scripts/ScriptsProveedores.js"></script>
          <script src="Scripts/Alertas/proveedores/ScriptAlertProveedores.js"></script>
    <script src="Scripts/Tablas/ScriptsTablaFiltroProveedores.js"></script>
    <script src="Scripts/exportar/Proveedores/ArchivosAExcel.js"></script>
    <script src="Scripts/exportar/Proveedores/tableToExcel.js"></script>

</asp:Content>
