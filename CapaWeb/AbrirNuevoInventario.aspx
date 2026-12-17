<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="AbrirNuevoInventario.aspx.cs" Inherits="CapaWeb.AbrirNuevoInventario" %>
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
                             <h3 class="card-title">APERTURA DE INVENTARIO DIARIO</h3>
                        </div>
                         <div class="card-body">
                             <div class="form-group">
                                  <div class="form-group">
                                <div class="row">
                                    <div class="col-md-9">
                                    
                                      <h1><span style="text-align:right">INVENTARIO APERTURADO AL :</span><asp:Label ID="lblfecha" runat="server" Text="Label"></asp:Label>  </h1>
                                   
                                 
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
