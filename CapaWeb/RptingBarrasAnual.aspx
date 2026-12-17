<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="RptingBarrasAnual.aspx.cs" Inherits="CapaWeb.RptingBarrasAnual" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div style="text-align:center">
    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
         <ProgressTemplate>
            
                      <img src="image/cargando.gif" alt="" width="150" height="129" />
            
         </ProgressTemplate>
    </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <br />
            <div class="row">
                <!-- left column -->
                <div class="col-md-12">
                    <div class="card card-primary">
                        <div class="card-header">
                            <h3 class="card-title">REPORTE DE BARRAS ANUAL DE COMPRAS Y VENTAS </h3>
                        </div>
                        <div class="card-body">
                            <div class="form-group">
                                <div class="row">
                                    
                                     <div class="col-md-2"></div>
                                     <div class="col-md-2" style='text-align:right'>
                                         <h4>
                                             <span  style="text-align:right">AÑO: </span> <asp:Label ID="lblaño" runat="server" Text=""></asp:Label>
                                           
                                         </h4>
                                        
                                     </div>
                                     <div class="col-md-2" style='text-align:left'>
                                         <h4>
                                              <span  style="text-align:right">TIEMPO ATRAS:</span>
                                         </h4>
                                        
                                     </div>
                                    <div class="col-md-1">
                                        <asp:TextBox ID="txtnumeroaños" class="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                      <div class="col-md-2">
                                           <%--<button type="button" id="btnGuardarVenta" class="btn btn-block bg-gradient-primary btn-sm" >Guardar Venta&nbsp;<i class="icon-compras"></i></button>--%>
                                          <asp:LinkButton ID="lnkverinforme" runat="server"  class="btn btn-block bg-gradient-primary btn-sm" OnClick="lnkverinforme_Click"  >Ver Informe</asp:LinkButton>
                                      </div>
                                    <div class="col-md-3"></div>
                                    
                                </div>
                                <div class="row">
                                    <div class="col-md-12">
                                       <%-- <rsweb:ReportViewer ID="ReportViewer1" runat="server" Height="586px" Width="300px"></rsweb:ReportViewer>--%>
                                          <rsweb:ReportViewer ID="RptImpInforme" runat="server" Height="950px" Width="979px"></rsweb:ReportViewer>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>

            </div>

        </ContentTemplate>

    </asp:UpdatePanel>
</asp:Content>
