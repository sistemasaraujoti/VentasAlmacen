<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="ConsultarCompras.aspx.cs" Inherits="CapaWeb.ConsultarCompras" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <br />
            <div class="row">
                <div class="col-md-12">
                    <div class="card card-primary">
                        <div class="card-header">
                             <h3 class="card-title">CONSULTA DE COMPROBANTE DE COMPRAS POR FECHAS</h3>
                        </div>
                        <div class="card-body">
                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-3">
                                      
                                    <button type="button" class="btn btn-block btn-success" id="btnTableToExcel" ><i class="icon-excel"></i>&nbsp;&nbsp;EXPORTAR A EXCEL</button>
                                    </div>
                                    <div class="col-md-1" style="text-align:right">
                                      <span style="text-align:right">Desde:</span>  
                                    </div>
                                    <div class="col-md-2">
                                         <div class="input-group date" id="reservationdatex" data-target-input="nearest">
                      
                            <asp:TextBox ID="txtdesde" runat="server" class="form-control form-control-sm datetimepicker-input" data-target="#reservationdatex"></asp:TextBox>
                        <div class="input-group-append" data-target="#reservationdatex" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                                    </div>
                                    <div class="col-md-1" style="text-align:right">
                                      <span style="text-align:right">Hasta:</span>  
                                    </div>
                                    <div class="col-md-2">
                                         <div class="input-group date" id="reservationdate" data-target-input="nearest">
                      
                            <asp:TextBox ID="txthasta" runat="server" class="form-control form-control-sm datetimepicker-input" data-target="#reservationdate"></asp:TextBox>
                        <div class="input-group-append" data-target="#reservationdate" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                                    </div>

                                    <div class="col-md-3">
                                       
                                        <asp:LinkButton ID="lnkconsultarcompras"  class="btn btn-block btn-primary" runat="server" OnClick="lnkconsultarcompras_Click" ><span style="color:white"><i class="icon-buscar"></i>&nbsp;CONSULTAR</span> </asp:LinkButton>
                                    </div>
                                </div>

                            </div>
                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-12" style='text-align:center'>
                                        <h3>
                                            <asp:Label ID="lblcompras" runat="server" Text="" class="text-info"></asp:Label>

                                        </h3>
                                    </div>
                                    
                                </div>
                            </div>

                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-12">
                                        <table id="data" class="table table-sm" >
                                            <caption style="display:none">
                                              

                                            <thead>
                                                <tr>
                                                    <th>N°</th>
                                                    <th>FECHA</th>
                                                    <th>TIPO DOC.</th>
                                                    <th>DOCUMENTO</th>
                                                    <th >PROVEEDOR</th>
                                                    <th >RUC</th>
                                                    <th>TIPO PAGO</th>
                                                    <th style='text-align:center'>TOTAL</th>
                                                    <th style='display:none'>subtotal</th>
                                                    <th style='display:none'>igv</th>
                                                    <th>ESTADO</th>
                                                   
                                                </tr>
                                            </thead>
                                             <tbody>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHoldercompras" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </tbody>
                                            <tfoot>
                                                <tr>
                                                    <th>N°</th>
                                                    <th>FECHA</th>
                                                    <th>TIPO DOC.</th>
                                                    <th>DOCUMENTO</th>
                                                    <th >PROVEEDOR</th>
                                                    <th >RUC</th>
                                                    <th>TIPO PAGO</th>
                                                    <th style='text-align:center'>TOTAL</th>
                                                    <th style='display:none'>subtotal</th>
                                                    <th style='display:none'>igv</th>
                                                    <th >ESTADO</th>
                                                     
                                                </tr>
                                            </tfoot>
                                        </table>
                                    </div>                                  
                            </div>
                                  <div class="row" style="display:none">
                                    <div class="col-md-12">
                                        <table id="data2" class="table table-sm" >
                                            <caption style="display:none">
                                              <span style="font-size:medium"><strong> <asp:Label ID="lblcompra" runat="server" Text=""></asp:Label></strong></span>  </caption>

                                            <thead>
                                                <tr>
                                                    <th>N°</th>
                                                    <th>FECHA</th>
                                                    <th>TIPO DOC.</th>
                                                    <th>DOCUMENTO</th>
                                                    <th >PROVEEDOR</th>
                                                    <th >RUC</th>
                                                    <th>TIPO PAGO</th>
                                                    <th style='text-align:center'>TOTAL</th>                                                  
                                                    <th>ESTADO</th>
                                                   
                                                </tr>
                                            </thead>
                                             <tbody>
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHolderComprasDos" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </tbody>
                                            <tfoot>
                                                <tr>
                                                   <th>N°</th>
                                                    <th>FECHA</th>
                                                    <th>TIPO DOC.</th>
                                                    <th>DOCUMENTO</th>
                                                    <th >PROVEEDOR</th>
                                                    <th >RUC</th>
                                                    <th>TIPO PAGO</th>
                                                    <th style='text-align:center'>TOTAL</th>                                                  
                                                    <th>ESTADO</th>
                                                </tr>
                                            </tfoot>
                                        </table>
                                    </div>

                                </div>
                           
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal fade" id="modalConsultarCompras">
        <div class="modal-dialog modal-lg">
          <div class="modal-content">
            <div class="modal-header">
              <h4 class="modal-title">DETALLE DE COMPRA</h4>
              <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                <span aria-hidden="true">&times;</span>
              </button>
            </div>
            <div class="modal-body">
              <div id="accordion">
                  <div class="card card-primary">
                    <div class="card-header">
                      <h4 class="card-title">
                        <a data-toggle="collapse" data-parent="#accordion" href="#collapseOne">
                          Click Para Ver Informacion Del Proveedor
                        </a>
                      </h4>
                    </div>
                    <div id="collapseOne" class="panel-collapse collapse in">
                      <div class="card-body">
                        <table id="dataprov" class="table table-bordered table-sm">
                            <tbody>
                                <tr>
                                    <td>
                                        <span><b>PROVEEDOR</b></span>
                                    </td>
                                    <td colspan="2">
                                        <span id="razonsocial"></span>
                                    </td>
                                    <td>
                                         <span><b>SERIE</b></span>
                                    </td>
                                    <td>
                                        <span id="nserie"></span>
                                    </td>
                                    <td>
                                         <span><b>N°COMPROBRANTE</b></span>
                                    </td>
                                    <td>
                                        <span id="ncomprobante"></span>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <span><b>R.U.C.</b></span>
                                    </td>
                                    <td>
                                        <span id="ruc"></span>
                                    </td>
                                    <td>
                                         <span><b>TIPO CONTRIBUYENTE</b></span>
                                    </td>
                                    <td colspan="2">
                                        <span id="tpersona"></span>
                                    </td>
                                    <td>
                                         <span><b>TIPO PAGO</b></span>
                                    </td>
                                    <td>
                                        <span id="tipopago"></span>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <span><b>DIRECCION</b></span>
                                    </td>
                                     <td colspan="4">
                                         <span id="direccion"></span>
                                    </td>
                                    <td>
                                        <span><b>FECHA COMPRA</b></span>
                                    </td>
                                    <td>
                                        <span id="fechacompra"></span>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                         

                      </div>
                    </div>
                  </div>
              </div>
                        <br />
                           <div class="form-group">
                               <div id="cargando" class="row" >
                          <div class="col-md-6"></div>
                          <div class="col-md-6">
                              <img src="image/loader.gif" />
                          </div>
                          
                      </div><br />
                                <div class="row">
                                    <div class="col-md-12">
                                        <table id="DtDetalleCompra" class="table table-sm">
                                             <thead>
                                                <tr>
                                                    <th style="text-align: center">CANTIDAD</th>
                                                    <th>PRODUCTO</th>
                                                    <th>MARCA</th>
                                                    <th style="text-align: center">PRECIO</th>
                                                    <th style="text-align: center">IMPORTE</th>
                                                </tr>
                                             </thead>
                                            <tbody>

                                            </tbody>
                                        </table>
                                    </div>
                                </div>
                               <div class="row">
                                  
                                    <div class="col-md-8"></div>
                                   <div class="col-md-2" style="text-align:center"><b>SUB TOTAL<br />IGV<br />TOTAL</b></div>
                                   <div class="col-md-2" style="text-align:center"><b><span id="dsubtotal"></span><br /><span id="digv"></span><br /><span id="dtotal" ></span></b></div>
                               </div>

                                </div>
            </div>
            <div class="modal-footer justify-content-between">
              <%--<button type="button" class="btn btn-default" data-dismiss="modal">Close</button>--%>
             &nbsp; <button type="button" class="btn btn-danger" data-dismiss="modal">Cerrar</button>
            </div>
          </div>
          <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
      </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script src="Scripts/ScriptsConsultarCompraPorFechas.js"></script>
    <script src="Scripts/exportar/ConsultarCompras/ArchivosAExcel.js"></script>
    <script src="Scripts/exportar/ConsultarCompras/tableToExcel.js"></script>
</asp:Content>
