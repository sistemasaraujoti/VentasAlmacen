<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="RptProductosMasVendidos.aspx.cs" Inherits="CapaWeb.RptProductosMasVendidos" %>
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
                <div class="col-md-12">
                    <div class="card card-primary">
                        <div class="card-header">
                             <h3 class="card-title">REPORTE DE PRODUCTOS MAS VENDIDOS</h3>
                        </div>
                        <div class="card-body">
                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-2">                                      
                                  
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
                                       
                                        <asp:LinkButton ID="lnkconsultarPRODUCTOS"  class="btn btn-block btn-primary" runat="server" OnClick="lnkconsultarPRODUCTOS_Click"  ><span style="color:white"><i class="icon-buscar"></i>&nbsp;CONSULTAR</span> </asp:LinkButton>
                                    </div>
                                    <div class="col-md-1"></div>
                                </div>

                            </div>
                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-12" >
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
