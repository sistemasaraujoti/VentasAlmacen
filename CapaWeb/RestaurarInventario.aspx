<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="RestaurarInventario.aspx.cs" Inherits="CapaWeb.RestaurarInventario" %>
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
                            <h3 class="card-title">RESUMEN DE SALDOS Y MOVIMIENTOS DE PRODUCTOS</h3>
                        </div>
                        <div class="card-body">
                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-3">
                                      
                                    <button type="button" class="btn btn-block btn-success" id="btnTableToExcel" ><i class="icon-excel"></i>&nbsp;&nbsp;EXPORTAR A EXCEL</button>
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                    <div class="col-md-3">
                                         <div class="input-group date" id="reservationdate" data-target-input="nearest">
                      
                            <asp:TextBox ID="txtfechaconsulta" runat="server" class="form-control form-control-sm datetimepicker-input" data-target="#reservationdate"></asp:TextBox>
                        <div class="input-group-append" data-target="#reservationdate" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                                    </div>
                                    <div class="col-md-3">
                                        <%--<button type="button" class="btn btn-block btn-primary" id="btnAddalmacen" data-toggle="modal" data-target="#modal-default"><i class="icon-buscar"></i>&nbsp;CONSULTAR</button>--%>
                                        <%--<asp:HyperLink ID="btnconsultarinventario"  class="btn btn-block btn-primary" runat="server"><span style="color:white"><i class="icon-buscar"></i>&nbsp;CONSULTAR</span> </asp:HyperLink>--%>
                                        <asp:LinkButton ID="lnkconsultarinventario"  class="btn btn-block btn-primary" runat="server" OnClick="lnkconsultarinventario_Click"><span style="color:white"><i class="icon-buscar"></i>&nbsp;CONSULTAR</span> </asp:LinkButton>
                                    </div>
                                </div>

                            </div>
                            

                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-12" style='text-align:center'>
                                        <h3>
                                            <asp:Label ID="lblinv" runat="server" Text="" class="text-info"></asp:Label>

                                        </h3>
                                    </div>
                                    
                                </div>
                            </div>

                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-12">
                                        <table id="data" class="table table-sm">
                                            <thead>
                                                <tr>
                                                    <th>N°</th>
                                                    <th>PRODUCTO</th>
                                                    <th>MARCA</th>
                                                    <th>UNIDAD DE MEDIDA</th>
                                                    <th style='text-align:center'>SALDO INICIAL</th>
                                                    <th style='text-align:center'>ENTRADA.</th>
                                                    <th style='text-align:center'>SALIDA.</th>
                                                    <th style='text-align:center'>SALDO</th>
                                                </tr>
                                            </thead>
                                             <tbody>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHolderInventario" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                </tbody>
                                            <tfoot>
                                                <tr>
                                                    <th>N°</th>
                                                    <th>PRODUCTO</th>
                                                    <th>MARCA</th>
                                                    <th>UNIDAD DE MEDIDA</th>
                                                    <th style='text-align:center'>SALDO INICIAL</th>
                                                    <th style='text-align:center'>ENTRADA.</th>
                                                    <th style='text-align:center'>SALIDA.</th>
                                                    <th style='text-align:center'>SALDO</th>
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
                                              <span style="font-size:medium"><strong> <asp:Label ID="lblinventx" runat="server" Text="LISTADO DE ALMACENES"></asp:Label></strong></span>  </caption>
                                            <thead>
                                                <tr>
                                                    <th>N°</th>
                                                    <th>PRODUCTO</th>
                                                    <th>MARCA</th>
                                                    <th>UNIDAD DE MEDIDA</th>
                                                    <th style='text-align:center'>SALDO INICIAL</th>
                                                    <th style='text-align:center'>ENTRADA.</th>
                                                    <th style='text-align:center'>SALIDA.</th>
                                                    <th style='text-align:center'>SALDO</th>
                                                </tr>
                                            </thead>
                                             <tbody>
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <asp:PlaceHolder ID="PlaceHolderInventario2" runat="server"></asp:PlaceHolder>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                </tbody>
                                            <tfoot>
                                                <tr>
                                                    <th>N°</th>
                                                    <th>PRODUCTO</th>
                                                    <th>MARCA</th>
                                                    <th>UNIDAD DE MEDIDA</th>
                                                    <th style='text-align:center'>SALDO INICIAL</th>
                                                    <th style='text-align:center'>ENTRADA.</th>
                                                    <th style='text-align:center'>SALIDA.</th>
                                                    <th style='text-align:center'>SALDO</th>
                                                </tr>
                                            </tfoot>
                                        </table>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script src="Scripts/exportar/RestaurarInventario/ArchivosAExcel.js"></script>
    <script src="Scripts/exportar/RestaurarInventario/tableToExcel.js"></script>
</asp:Content>
