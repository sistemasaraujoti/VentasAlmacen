<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="Clientes.aspx.cs" Inherits="CapaWeb.Clientes" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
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
                            <h3 class="card-title">CLIENTES</h3>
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
                                        <button type="button" class="btn btn-block btn-primary" id="btnAddClientes" data-toggle="modal" data-target="#modal-lg"><i class="icon-anadir"></i>&nbsp;NUEVO CLIENTE</button>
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
                                        <input id="txtclientesfiltro" type="text" class="form-control form-control-sm" placeholder="Search" AutoComplete="off" onkeyup="Buscar();"/>
                                     
                                    </div>
                                </div>
                            </div>

                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-12">
                                         <table id="data" class="table table-sm">
                                       
                                <thead>
                                    <tr>
                                       <th style='display: none;'>Codcliente</th>                                        
                                        <th>Ruc</th>
                                        <th>Paterno</th>
                                        <th>Materno</th>
                                        <th>Nombres</th>
                                        <th>R. Social</th>
                                        <th>Telefono</th>
                                        <th>Celular</th>
                                        <th style='display: none;'>Tip. Per.</th>
                                        <th style='display: none;'>Domicilio</th>
                                        <th style='display: none;'>DNI</th>
                                       <th style='display: none;'>Email</th>
                                        <th style='display: none;'>Fecreg</th>
                                        <th style='display: none;'>fecmod</th>
                                         <th style='display: none;'>codtipopersona</th>
                                        <th style='display: none;'>codlocal</th>
                                        <th style='display: none;'>codusuario</th>
                                      
                                        
                                         <th>Acciones</th>
                                       <%-- <th></th>--%>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHolderClientes" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                </tbody>
                                <tfoot>
                                    <tr>
                                         <th style='display: none;'>Codcliente</th>                                        
                                        <th>Ruc</th>
                                        <th>Paterno</th>
                                        <th>Materno</th>
                                        <th>Nombres</th>
                                        <th>R. Social</th>
                                        <th>Telefono</th>
                                        <th>Celular</th>
                                        <th style='display: none;'>Tip. Per.</th>
                                        
                                        <th style='display: none;'>Domicilio</th>
                                        <th style='display: none;'>DNI</th>
                                       <th style='display: none;'>Email</th>
                                        <th style='display: none;'>Fecreg</th>
                                        <th style='display: none;'>fecmod</th>
                                        <th style='display: none;'>codtipopersona</th>
                                        <th style='display: none;'>codlocal</th>
                                        <th style='display: none;'>codusuario</th>
                                      
                                        
                                         <th>Acciones</th>
                                      <%-- <th></th>--%>
                                    </tr>
                                </tfoot>
                            </table>
                                    </div>
                                </div>
                                <%--TABLA PARA DESCARGAR EN EXCEL--%>
                                <div class="row" style="display:none">
                                    <div class="col-md-12">
                                         <table id="data2" class="table table-sm">
                                       <caption style="display:none">
                                              <span style="font-size:medium"><strong> <asp:Label ID="lblalmacenx" runat="server" Text="LISTADO DE CLIENTES"></asp:Label></strong></span>  </caption>
                                <thead>
                                    <tr>
                                                                          
                                        <th>Ruc</th>
                                        <th>Paterno</th>
                                        <th>Materno</th>
                                        <th>Nombres</th>
                                        <th>R. Social</th>
                                        <th>Telefono</th>
                                        <th>Celular</th>
                                        
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHolderClientes2" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                </tbody>
                                <tfoot>
                                    <tr>
                                                                          
                                        <th>Ruc</th>
                                        <th>Paterno</th>
                                        <th>Materno</th>
                                        <th>Nombres</th>
                                        <th>R. Social</th>
                                        <th>Telefono</th>
                                        <th>Celular</th>
                                        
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
                          <%--  <button type="submit" class="btn btn-primary">Submit</button>--%>
                        </div>

                    </div>


                </div>
                <!--/.col (left) -->
                <!-- right column -->

                <!--/.col (right) -->
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <%--MODAL AGREGAR CLIENTE--%>
         <div class="modal fade" id="modal-lg">
        <div class="modal-dialog modal-lg">
          <div class="modal-content">
            <div class="modal-header">
              <h4 class="modal-title">Nuevo Cliente</h4>
              <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                <span aria-hidden="true">&times;</span>
              </button>
            </div>
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
            <div class="modal-body">
             <%--<div class="form-group">--%>
                 <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">RUC (OBLIGATORIO):</label><br />

                                <asp:TextBox ID="txtruccliente" class="form-control form-control-sm" runat="server" placeholder="Ruc (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                          <ajaxToolkit:FilteredTextBoxExtender ID="ftetxtrucclie" runat="server" FilterType="Numbers" TargetControlID="txtruccliente"/>       
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">TIPO DE PERSONA (OBLIGATORIO):</label><br />

                          <asp:DropDownList ID="ddltipopersona" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                            </div>
                 </div><br />
                 <div class="row">
                     <div class="col-md-12">
                          <label for="exampleInputEmail1">RAZON SOCIAL: (OBLIGATORIO)</label><br />

                                 <asp:TextBox ID="txtrazonsocialclientes" class="form-control form-control-sm" runat="server" placeholder="Razon Social" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>

                            </div>
                      
                 </div><br />
                  <div class="row">
                     <div class="col-md-4">
                          <label for="exampleInputEmail1">PATERNO:</label><br />

                                 <asp:TextBox ID="txtpaternoclientes" class="form-control form-control-sm" runat="server" placeholder="Paterno" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                         <ajaxToolkit:FilteredTextBoxExtender ID="ftetxtpaternoclientes" runat="server"  TargetControlID="txtpaternoclientes" Enabled="True" ValidChars="ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyzüÜáéíóúÁÉÍÓ"/>
                            </div>
                      <div class="col-md-4">
                           <label for="exampleInputEmail1">MATERNO:</label><br />

                               <asp:TextBox ID="txtmaternoclientes" class="form-control form-control-sm" runat="server" placeholder="Materno" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                           <ajaxToolkit:FilteredTextBoxExtender ID="ftetxtmaternoclientes" runat="server"  TargetControlID="txtmaternoclientes" Enabled="True" ValidChars="ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyzüÜáéíóúÁÉÍÓ"/>
                            </div>
                      <div class="col-md-4">
                           <label for="exampleInputEmail1">NOMBRES:</label><br />

                                <asp:TextBox ID="txtnombresclientes" class="form-control form-control-sm" runat="server" placeholder="Nombres" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                          <ajaxToolkit:FilteredTextBoxExtender ID="ftetxtnombres" runat="server"  TargetControlID="txtnombresclientes" Enabled="True" ValidChars="ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyzüÜáéíóúÁÉÍÓ"/>
                            </div>
                 </div><br />
                 
                 <div class="row">
                     <div class="col-md-4">
                          <label for="exampleInputEmail1">TELEFONO:</label><br />

                                 <asp:TextBox ID="txttelefonoclientes" class="form-control form-control-sm" runat="server" placeholder="Telefono" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                         <ajaxToolkit:FilteredTextBoxExtender ID="ftetxttelefono" runat="server" FilterType="Numbers" TargetControlID="txttelefonoclientes"/>       
                            </div>
                      <div class="col-md-4">
                           <label for="exampleInputEmail1">CELULAR:</label><br />

                               <asp:TextBox ID="txtcelularclientes" class="form-control form-control-sm" runat="server" placeholder="Celualr" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                          <ajaxToolkit:FilteredTextBoxExtender ID="ftetxtcelular" runat="server" FilterType="Numbers" TargetControlID="txtcelularclientes"/>   
                            </div>
                      <div class="col-md-4">
                           <label for="exampleInputEmail1">DNI:</label><br />

                                <asp:TextBox ID="txtdniclientes" class="form-control form-control-sm" runat="server" placeholder="DNI" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                          <ajaxToolkit:FilteredTextBoxExtender ID="ftedni" runat="server" FilterType="Numbers" TargetControlID="txtdniclientes"/>   
                            </div>
                 </div><br />
                 
                 <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">DOMICILIO:</label><br />

                                <asp:TextBox ID="txtdomicilioclientes" class="form-control form-control-sm" runat="server" placeholder="Domicilio" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">E-mail:</label><br />

                                <asp:TextBox ID="txtemailclientes" class="form-control form-control-sm" runat="server" placeholder="E-mail" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div>

            <%-- </div>--%>
            </div>
      
                <div class="modal-footer justify-content-between">
              <button type="button" class="btn btn-danger" data-dismiss="modal">Cancelar</button>
              <%--<button type="button" class="btn btn-primary">Save changes</button>--%>
                <asp:Button ID="btnguardarClientes" runat="server" Text="Guardar Cliente" class="btn btn-primary" OnClick="btnguardarClientes_Click" />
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
              <h4 class="modal-title">Editar Cliente</h4>
              <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                <span aria-hidden="true">&times;</span>
              </button>
            </div>
                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
            <ContentTemplate>
            <div class="modal-body">
             <%--<div class="form-group">--%>
                <div class="row" style="display:none" >
                     <div class="col-md-12">
                      <%--   <asp:Label ID="lblrucclienteEditar" runat="server" Text=""></asp:Label>--%>
                         <asp:TextBox ID="txtcodigoclienteditar" runat="server"></asp:TextBox>
                        
                     </div>
                </div>
                 <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">RUC (OBLIGATORIO):</label><br />

                                <asp:TextBox ID="txtrucclienteEditar" class="form-control form-control-sm" runat="server" placeholder="Ruc (Obligatorio)" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                      <ajaxToolkit:FilteredTextBoxExtender ID="fteruceditar" runat="server" FilterType="Numbers" TargetControlID="txtrucclienteEditar"/>       
                     </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">TIPO DE PERSONA (OBLIGATORIO):</label><br />

                          <asp:DropDownList ID="ddltipopersonaEditar" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                            </div>
                 </div><br />
                 <div class="row">
                     <div class="col-md-12">
                          <label for="exampleInputEmail1">RAZON SOCIAL: (OBLIGATORIO)</label><br />

                                 <asp:TextBox ID="txtrazonsocialclientesEditar" class="form-control form-control-sm" runat="server" placeholder="Razon Social" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      
                 </div><br />
                  <div class="row">
                     <div class="col-md-4">
                          <label for="exampleInputEmail1">PATERNO:</label><br />

                                 <asp:TextBox ID="txtpaternoclientesEditar" class="form-control form-control-sm" runat="server" placeholder="Paterno" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                         <ajaxToolkit:FilteredTextBoxExtender ID="ftepaternoeditar" runat="server"  TargetControlID="txtpaternoclientesEditar" Enabled="True" ValidChars="ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyzüÜáéíóúÁÉÍÓ"/>
                     </div>
                      <div class="col-md-4">
                           <label for="exampleInputEmail1">MATERNO:</label><br />

                               <asp:TextBox ID="txtmaternoclientesEditar" class="form-control form-control-sm" runat="server" placeholder="Materno" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                           <ajaxToolkit:FilteredTextBoxExtender ID="ftematernoeditar" runat="server"  TargetControlID="txtmaternoclientesEditar" Enabled="True" ValidChars="ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyzüÜáéíóúÁÉÍÓ"/>
                            </div>
                      <div class="col-md-4">
                           <label for="exampleInputEmail1">NOMBRES:</label><br />

                                <asp:TextBox ID="txtnombresclientesEditar" class="form-control form-control-sm" runat="server" placeholder="Nombres" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                           <ajaxToolkit:FilteredTextBoxExtender ID="ftenombreseditar" runat="server"  TargetControlID="txtnombresclientesEditar" Enabled="True" ValidChars="ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyzüÜáéíóúÁÉÍÓ"/>
                            </div>
                 </div><br />
                 
                 <div class="row">
                     <div class="col-md-4">
                          <label for="exampleInputEmail1">TELEFONO:</label><br />

                                 <asp:TextBox ID="txttelefonoclientesEditar" class="form-control form-control-sm" runat="server" placeholder="Telefono" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                         <ajaxToolkit:FilteredTextBoxExtender ID="ftetxttelefonoeditar" runat="server" FilterType="Numbers" TargetControlID="txttelefonoclientesEditar"/>       
                            </div>
                      <div class="col-md-4">
                           <label for="exampleInputEmail1">CELULAR:</label><br />

                               <asp:TextBox ID="txtcelularclientesEditar" class="form-control form-control-sm" runat="server" placeholder="Celualr" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                          <ajaxToolkit:FilteredTextBoxExtender ID="ftetxtcelulareditar" runat="server" FilterType="Numbers" TargetControlID="txtcelularclientesEditar"/>       
                            </div>
                      <div class="col-md-4">
                           <label for="exampleInputEmail1">DNI:</label><br />

                                <asp:TextBox ID="txtdniclientesEditar" class="form-control form-control-sm" runat="server" placeholder="DNI" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                          <ajaxToolkit:FilteredTextBoxExtender ID="ftetxtdniclienteeditar" runat="server" FilterType="Numbers" TargetControlID="txtdniclientesEditar"/> 
                            </div>
                 </div><br />
                 
                 <div class="row">
                     <div class="col-md-6">
                          <label for="exampleInputEmail1">DOMICILIO:</label><br />

                                <asp:TextBox ID="txtdomicilioclientesEditar" class="form-control form-control-sm" runat="server" placeholder="Domicilio" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                      <div class="col-md-6">
                           <label for="exampleInputEmail1">E-mail:</label><br />

                                <asp:TextBox ID="txtemailclientesEditar" class="form-control form-control-sm" runat="server" placeholder="E-mail" AutoComplete="off" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                            </div>
                 </div>

            <%-- </div>--%>
            </div>
      
                <div class="modal-footer justify-content-between">
              <button type="button" class="btn btn-danger" data-dismiss="modal">Cancelar</button>
              <%--<button type="button" class="btn btn-primary">Save changes</button>--%>
                <asp:Button ID="btneditarCliente" runat="server" Text="Guardar Cliente" class="btn btn-primary" OnClick="btneditarCliente_Click"  />
            </div>
            </ContentTemplate>
        </asp:UpdatePanel>
            
          </div>
          <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
      </div>
  
   


    <script>
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
        function endRequestHandler() {
            $(".select2").select2({ width: "100%" });
            $(".chzn-container").css({ "width": "95%" });
            $(".chzn-drop").css({ "width": "95%" });
        }
    </script>
    <script src="Scripts/Scriptsclientes.js"></script>
    <script src="Scripts/Alertas/clientes/ScriptAlertClientes.js"></script>
    <script src="Scripts/Tablas/ScriptsTablaFiltroClientes.js"></script>

    <script src="Scripts/exportar/clientes/ArchivosAExcel.js"></script>
    <script src="Scripts/exportar/clientes/tableToExcel.js"></script>
</asp:Content>
