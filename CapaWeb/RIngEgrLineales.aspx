<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="RIngEgrLineales.aspx.cs" Inherits="CapaWeb.RIngEgrLineales" %>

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
                            <h3 class="card-title">REPORTE MENSUAL DE VENTAS GRAFICO LINEAS</h3>
                        </div>
                        <div class="card-body">
                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-3">
                                      
                                   
                                    </div>
                                    <div class="col-md-1" style="text-align:right">
                                        <h4>
                                            <span style="text-align:right">AÑO:</span>  
                                        </h4>
                                      
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlaño" runat="server"  class="form-control form-control-sm select2"></asp:DropDownList>
                                    </div>
                                    
                                    <div class="col-md-3">
                                          <asp:LinkButton ID="lnkconsultaringresosegresos"  class="btn btn-block btn-primary" runat="server" OnClick="lnkconsultaringresosegresos_Click"  ><span style="color:white"><i class="icon-buscar"></i>&nbsp;VER INFORME</span> </asp:LinkButton>
                                    </div>

                                    <div class="col-md-3">
                                       
                                      
                                    </div>
                                    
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
