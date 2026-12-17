<%@ Page Title="" Language="C#" MasterPageFile="~/Ventas.Master" AutoEventWireup="true" CodeBehind="Permisos.aspx.cs" Inherits="CapaWeb.Permisos" %>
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
                    <div class="card card-primary">
                        <div class="card-header">
                            <h3 class="card-title">PERMISOS DE PERFILES</h3>
                        </div>
                        <div class="card-body">
                            <div class="form-group">
                                <div class="row">
                                    <div class="col-md-2">
                                      
                                    </div>
                                    <div class="col-md-1" style="text-align:right">
                                        <h4>
                                            <span style="text-align:right">PERFIL</span>  
                                        </h4>
                                      
                                    </div>
                                    <div class="col-md-4">
                                        <asp:DropDownList ID="ddlperfil" runat="server"  class="form-control form-control-sm select2" AutoPostBack="True" OnSelectedIndexChanged="ddlperfil_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                    
                                    <div class="col-md-3">
                                        <asp:LinkButton ID="lnkguardarpermisos"  class="btn btn-block btn-primary" runat="server" OnClick="lnkguardarpermisos_Click"><span style="color:white"><i class="icon-guardar"></i>&nbsp;GUARDAR</span> </asp:LinkButton>
                                          <%--<asp:LinkButton ID="lnkconsultarcompras"  class="btn btn-block btn-primary" runat="server" OnClick="lnkconsultarcompras_Click" ><span style="color:white"><i class="icon-buscar"></i>&nbsp;CONSULTAR</span> </asp:LinkButton>--%>
                                    </div>

                                    <div class="col-md-2">
                                       
                                      
                                    </div>
                                    
                                </div>
                                <div class="row">
                                    <div class="col-md-3"></div>
                                    <div class="col-md-6">
                                      <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                       <ContentTemplate>
                                           <asp:TreeView ID="TreeView1" runat="server" ShowCheckBoxes="All"></asp:TreeView>
                                       </ContentTemplate>
                                      </asp:UpdatePanel>
                                        
                                    </div>
                                    <div class="col-md-3"></div>
                                </div>
                                <%--<div class="row">
                                     <div class="col-md-4"></div>
                                    <div class="col-md-4">
                                        
                                    </div>
                                    <div class="col-md-4"></div>
                                </div>--%>
                            </div>
                        </div>
                    </div>
                </div>

            </div>

        </ContentTemplate>

    </asp:UpdatePanel>

    <script>
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
        function endRequestHandler() {
            $(".select2").select2({ width: "100%" });
            $(".chzn-container").css({ "width": "95%" });
            $(".chzn-drop").css({ "width": "95%" });
        }
    </script>
    <script src="Scripts/Alertas/usuario_perfil/ScriptAlertUsuarioPerfil.js"></script>
</asp:Content>
