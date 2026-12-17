<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="Ventas.aspx.cs" Inherits="CapaWeb.Ventas1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <%--css autocomplete--%>
    <link href="CSS/AutoComplete/jquery-ui-Autocomplete.css" rel="stylesheet" />
     <%--AQUI ESTA LA LINEA EL SEPARADOR HORIZONTAL--%>
     <link href="CSS/InputsEnTabla.css" rel="stylesheet" />
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <br />
    <div class="row" id="ticket" style="display:none">
        <div class="col-md-6">

        </div>
        <div class="col-md-6"></div>
    </div>

    <div class="row">
         <div class="col-md-8">
            <div class="card">
              <div class="card-header">
                <h3 class="card-title">VENTAS</h3>
              </div>
              <!-- /.card-header -->
              <div class="card-body p-0">

                  <div class="form-group">
                                 <div class="row">
                                    
                        <div class="col-md-1"></div>
                          <div class="col-md-10">
                             <%-- <label for="exampleInputEmail1">Buscar Por Nombre o Codigo de Barras:</label>--%>
                            <br />
                               <%--<asp:TextBox ID="txtdireccion" class="form-control form-control-sm BlockDeletion" runat="server" placeholder="Direccion" ></asp:TextBox>--%>
                               <div class="input-group input-group-sm">
                                   <b>Producto:</b>
                                    <asp:TextBox ID="txtproductoventafiltro" runat="server" class="form-control form-control-sm Focus" ReadOnly="False"></asp:TextBox>
                                                     <span class="input-group-append">
                                      <button type="button" class="btn btn-info btn-flat" id="btnbuscarproductoventas">Buscar!</button>
                                <%--<asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>--%>
                                       <%-- <asp:LinkButton ID="lnkbuscar" runat="server" class="btn btn-info btn-flat" Height="31px" >Buscar!</asp:LinkButton>--%>
                                   <%-- </ContentTemplate>
                                </asp:UpdatePanel>--%>
                                
                                    </span>
                                </div>
                          </div>
                    <div class="col-md-1"></div>
                      </div>
                      <div id="cargando" class="row" >
                          <div class="col-md-6"></div>
                          <div class="col-md-6">
                              <img src="image/loader.gif" />
                          </div>
                          
                      </div>
                            </div>

                  

                <table class="table table-sm" id="DtTablaVentas">
                  <thead>
                    <tr>
                      <th style="width: 10px">#</th>
                     
                      <th>PRODUCTO</th>
                      <th>MARCA</th>
                         <th >CANT.</th>
                      <th>PRECIO</th>
                      <th>IMPORTE</th>
                        <th>Elim.</th>

                        <th style='display:none;'>codproducto</th>
                        <th style='display:none;'>codbarras</th>
                        <th style='display:none;'>codmarca</th>
                        <th style='display:none;'>codunidad</th>
                        <th style='display:none;'>codcategoria</th>
                    </tr>
                  </thead>
                  <tbody id="ajuste">
                      <%--<tr>
                          <td class="rank"><span></span></td>
                       
                       <td>rexona</td>
                       <td>rexona</td>
                       <td><input  type="number" class="InputCantidad input"  value="1" /></td>
                       <td><input id="Text2" type="number" class="InputPrecio input"  value="25" /></td>
                       <td><input type="text" class="monto total" value="0" disabled></td>
                       <td><button type="button" class="btn btn-block bg-gradient-danger btn-xs" onclick="deleteRow(this)"><i class="icon-recicle"></i></button></td>

                       <td style="display:none;">' + json.codproducto + '</td>
                       <td style="display:none;">' + json.codmarca + '</td>
                       <td style="display:none;">' + json.codunidad + '</td>
                       <td style="display: none;">' + json.codcategoria + '</td>
                      </tr>--%>
                     <%--  <tr style='display:none;'>
                      <td>1</td>
                      <td style="width: 10px;"><input id="Text1" type="text" class="InputCantidad"  value="0" /></td>
                      <td>
                       producto de prueba
                      </td>
                      <td>PORTUGAL</td>
                      <td><input id="Text2" type="text" class="InputPrecio"  value="0,00" /></td>
                      <td>0,00</td>
                           <td>0,00</td>

                           <td style='display:none;'>dd</td>
                           <td style='display:none;'>dd</td>
                           <td style='display:none;'>dd</td>
                           <td style='display:none;'>dd</td>

                    </tr>--%>
                   <%-- <tr>
                      <td>1.</td>
                      <td style='display:none;'>Update software</td>
                      <td>
                        <div class="progress progress-xs">
                          <div class="progress-bar progress-bar-danger" style="width: 55%"></div>
                        </div>
                      </td>
                      <td><span class="badge bg-danger">55%</span></td>
                    </tr>
                    <tr>
                      <td>2.</td>
                      <td style='display:none;'>Clean database</td>
                      <td>
                        <div class="progress progress-xs">
                          <div class="progress-bar bg-warning" style="width: 70%"></div>
                        </div>
                      </td>
                      <td><span class="badge bg-warning">70%</span></td>
                    </tr>
                    <tr>
                      <td>3.</td>
                      <td style='display:none;'>Cron job running</td>
                      <td>
                        <div class="progress progress-xs progress-striped active">
                          <div class="progress-bar bg-primary" style="width: 30%"></div>
                        </div>
                      </td>
                      <td><span class="badge bg-primary">30%</span></td>
                    </tr>
                    <tr>
                      <td>4.</td>
                      <td style='display:none;'>Fix and squish bugs</td>
                      <td>
                        <div class="progress progress-xs progress-striped active">
                          <div class="progress-bar bg-success" style="width: 90%"></div>
                        </div>
                      </td>
                      <td><span class="badge bg-success">90%</span></td>
                    </tr>--%>
                  </tbody>
                </table>
                  <hr />
                  <br />
                   <div class="form-group">
                       <div class="row">
                            <div class="col-md-3">
                                
                               <%-- <button type="button" id="pruebita"  >Redireccionar</button>--%>
                            </div>
                            <div class="col-md-3">
                                <button type="button" id="btnGuardarVenta" class="btn btn-block bg-gradient-primary btn-sm" >Guardar Venta&nbsp;<i class="icon-compras"></i></button>
                            </div>
                            <div class="col-md-3">
                                 <button type="button" id="btnCancelarVenta" class="btn btn-block bg-gradient-danger btn-sm ">Vaciar Carrito&nbsp;<i class="icon-recicle"></i></button>
                            </div>
                            <div class="col-md-3"></div>
                       </div>
                   </div>
                  <br />
                  <div class="form-group" id="LosTotales" >
                      <div class="row">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp
                          
                          <div class="col-md-3">
               

                <div class="color-palette-set">
                  <div class="bg-orange color-palette" style="text-align:center; font-size:15px; font-family:Arial Black">TOTAL A PAGAR</div>
                  <div class="bg-orange disabled color-palette"><p id="tpagar" style="text-align:center;font-size:20px;font-family:Arial Black">0.00</p></div>
                </div>
              </div>
                          <div class="col-md-3">
             

                <div class="color-palette-set">
                  <div class="bg-indigo color-palette" style="text-align:center; font-size:15px; font-family:Arial Black">PAGA CON</div>
                  <div class="bg-indigo disabled color-palette"><p id="tpagacon" style="text-align:center;font-size:20px;font-family:Arial Black">0.00</p></div>
                </div>
              </div>
                          <div class="col-md-3">
             

                <div class="color-palette-set">
                  <div class="bg-success color-palette" style="text-align:center; font-size:15px; font-family:Arial Black">CAMBIO ES DE</div>
                  <div class="bg-success disabled color-palette"><p id="tcambio" style="text-align:center;font-size:20px;font-family:Arial Black">0.00</p></div>
                </div>
              </div>
                      </div>
                  </div>
              </div>
              <!-- /.card-body -->
            </div>
         </div>
         <div class="col-md-4">
             <div class="card card-blue">
                  <div class="card-header">
                           <p id="sumitatotal" style="color:white; font-size:30px; text-align:center" class="totales">S/. 0.00</p>
                 <%--     <label class="totales" style="color:white; font-size:30px; text-align:center">0.00</label>--%>
                  <%--    <asp:Label ID="Label1" Class="totales" runat="server" Text="Label"></asp:Label>--%>
                        </div>
                  <div class="card-body">
                        <div class="form-group">
                            <div class="row">
                                <div class="col-md-6">
                                   <%-- <p class="text-left">--%>
                                    <strong>DOCUMENTO</strong>
                                   <%-- </p>--%>
                                    <asp:DropDownList ID="ddldocumento" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                                </div>
                                <div class="col-md-6">
                                    <%--<p class="text-left">--%>
                                    <strong>TIPO PAGO</strong>
                                    <%--</p>--%>
                                    <asp:DropDownList ID="ddltipopago" runat="server" class="form-control form-control-sm select2"></asp:DropDownList>
                                </div>
                            </div><br />
                            <div class="row">
                                <div class="col-md-6">
                                   <%--<p class="text-left">--%>
                                    <strong>SERIE</strong>
                                    <%--</p>--%>
                                    <asp:TextBox ID="txtserie" runat="server" class="form-control form-control-sm" placeholder="Serie"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <%--<p class="text-left">--%>
                                    <strong>N° DE VENTA</strong>
                                   <%-- </p>--%>
                                    <asp:TextBox ID="txtnventa" runat="server" class="form-control form-control-sm" placeholder="N° venta"></asp:TextBox>
                                </div>
                            </div><br />
                            <div class="row">
                                <div class="col-md-12">
                                   <%-- <p class="text-left">--%>
                                    <strong>Fecha de Venta</strong>
                                   <%-- </p>--%>
                                    <%--<asp:TextBox ID="txtfechacompra" runat="server" class="form-control form-control-sm datetimepicker-input" data-target="#reservationdate" placeholder="N° venta"></asp:TextBox>--%>
                                     <div class="input-group date" id="reservationdate" data-target-input="nearest">
                       <%-- <input type="text" class="form-control form-control-sm datetimepicker-input" data-target="#reservationdate"/>--%>
                            <asp:TextBox ID="txtfechaventa" runat="server" class="form-control form-control-sm datetimepicker-input" data-target="#reservationdate"></asp:TextBox>
                        <div class="input-group-append" data-target="#reservationdate" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                                </div>
                            </div><br />
                            <div class="row">
                                <div class="col-md-12">
                                   <%-- <p class="text-left">--%>
                                    <strong>CLIENTE</strong>
                                    <%--</p>--%>
                                    <input id="txtclienteFiltro" type="text" class="form-control form-control-sm" placeholder="Cliente" onkeypress="nextFocus('txtproveedorFiltro', 'btnGuardarVenta')" />
                                    <%--<asp:TextBox ID="txtproveedorFiltro" runat="server" class="form-control form-control-sm" placeholder="Proveedor" ></asp:TextBox>--%>
                                </div>
                            </div><br />
                            <div class="row">
                                <div class="col-md-12">
                                    <%--<p class="text-left">--%>
                                    <strong>MONTO RECIBIDO</strong>
                                   <%-- </p>--%>
                                    <input id="txtmontorecibido" type="number" class="form-control form-control-sm" placeholder="Monto" />
                                    <%--<asp:TextBox ID="txtproveedorFiltro" runat="server" class="form-control form-control-sm" placeholder="Proveedor" ></asp:TextBox>--%>
                                </div>
                            </div>
                            <hr>
                            <div class="row">
                                <div class="col-md-6">
                                <%--  <p class="text-left">--%>
                                      SUB TOTAL :
                                 <%-- </p>--%>
                                </div>
                                <div class="col-md-6" style='text-align:right'>
                                    <span id="lblsubtotal" class="text-right">
                                      S/. 0.00
                                  </span>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                  <span id="lbligvN" class="text-left">
                                     <%-- IGV (18%):--%>
                                  </span>
                                </div>
                                <div class="col-md-6" style='text-align:right'>
                                    <span id="lbligv" class="text-right">
                                      S/. 0.00
                                  </span>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                 <%-- <p class="text-left">--%>
                                      TOTAL :
                                 <%-- </p>--%>
                                </div>
                                <div class="col-md-6" style='text-align:right'>
                                    <span id="lbltotal" class="text-right">
                                      S/. 0.00
                                  </span>
                                </div>
                            </div>
                        </div>
                  </div>
                 <div class="card-footer">
                           <%-- <button type="submit" class="btn btn-primary">Submit</button>--%>
                </div>
             </div>
         </div>
     </div>
    <%--MODAL PARA IMRPIMIR--%>
    <div class="modal fade" id="modalimrpimir">
        <div class="modal-dialog modal-sm">
          <div class="modal-content">
            <div class="modal-header">
              <h4 class="modal-title"></h4>
              <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                <span aria-hidden="true">&times;</span>
              </button>
            </div>
            <div class="modal-body">
                <p style="text-align:center">COMPROBANTE ALMACENADO!!</p>
                <p style="text-align:center">¿DESEA IMPRIMIR COMPROBANTE?</p>
            <%--  <p>One fine body&hellip;</p>
<asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>--%>
            </div>
            <div class="modal-footer justify-content-between">
               <%-- <a id="btnimp" class='btn btn-primary' target='_blank' href='RptImprimirComprobante.aspx' data-dismiss="modal" >&nbsp&nbsp&nbsp&nbsp&nbsp SI &nbsp&nbsp&nbsp&nbsp&nbsp</a>--%>
              <button id="btnimp" type="button" class="btn btn-primary" onclick="myFunction()" data-dismiss="modal">&nbsp&nbsp&nbsp&nbsp&nbsp SI &nbsp&nbsp&nbsp&nbsp&nbsp</button>
              <button id="btncancelimp" type="button" class="btn btn-danger" data-dismiss="modal">&nbsp&nbsp&nbsp&nbsp&nbsp NO &nbsp&nbsp&nbsp&nbsp&nbsp</button>
            </div>
          </div>
          <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
      </div>

      <%--MODAL PARA COMPROBAR STOCK--%>
    <div class="modal fade" id="modalstock">
        <div class="modal-dialog modal-sm">
          <div class="modal-content">
            <div class="modal-header">
              <h4 class="modal-title"></h4>
              <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                <span aria-hidden="true">&times;</span>
              </button>
            </div>
            <div class="modal-body">
                <p style="text-align:center">STOCK DISPONIBLE</p>
                <p style="text-align:center"><span id="spanstock"></span></p>
            <%--  <p>One fine body&hellip;</p>
<asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>--%>
            </div>
            <div class="modal-footer justify-content-between"  >
               <%-- <a id="btnimp" class='btn btn-primary' target='_blank' href='RptImprimirComprobante.aspx' data-dismiss="modal" >&nbsp&nbsp&nbsp&nbsp&nbsp SI &nbsp&nbsp&nbsp&nbsp&nbsp</a>--%>
             <%-- <button id="btnimp" type="button" class="btn btn-primary" onclick="myFunction()" data-dismiss="modal">&nbsp&nbsp&nbsp&nbsp&nbsp SI &nbsp&nbsp&nbsp&nbsp&nbsp</button>--%>
              &nbsp<button id="btnAceptStock" type="button" class="btn btn-danger" data-dismiss="modal"> ACEPTAR </button>
            </div>
          </div>
          <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
      </div>

       <%--MODAL PARA COMPROBAR STOCK--%>
    <div class="modal fade" id="modalproductorepetido">
        <div class="modal-dialog modal-sm">
          <div class="modal-content">
            <div class="modal-header">
              <h4 class="modal-title"></h4>
              <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                <span aria-hidden="true">&times;</span>
              </button>
            </div>
            <div class="modal-body">
               <%-- <p style="text-align:center">STOCK DISPONIBLE</p>--%>
                <p style="text-align:center"><span id="spanrepetido">EL PRODUTO YA SE ENCUENTRA EN LA CESTA</span></p>
            <%--  <p>One fine body&hellip;</p>
<asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>--%>
            </div>
            <div class="modal-footer justify-content-between"  >
               <%-- <a id="btnimp" class='btn btn-primary' target='_blank' href='RptImprimirComprobante.aspx' data-dismiss="modal" >&nbsp&nbsp&nbsp&nbsp&nbsp SI &nbsp&nbsp&nbsp&nbsp&nbsp</a>--%>
             <%-- <button id="btnimp" type="button" class="btn btn-primary" onclick="myFunction()" data-dismiss="modal">&nbsp&nbsp&nbsp&nbsp&nbsp SI &nbsp&nbsp&nbsp&nbsp&nbsp</button>--%>
              &nbsp<button id="btnAceptproductorepetido" type="button" class="btn btn-danger" data-dismiss="modal"> ACEPTAR </button>
            </div>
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
    <script src="Scripts/ScriptsVentas.js"></script>
    <script src="Scripts/Alertas/ventas/ScriptAlertVentas.js"></script>
   


</asp:Content>
