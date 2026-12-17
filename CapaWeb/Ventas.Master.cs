using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaEntidades;
using CapaReglas;
using System.Text;
using System.Web.Security;

namespace CapaWeb
{
    public partial class Ventas : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    lblpersonal.Text = "USUARIO: " + Session["personal"].ToString().ToUpper();
                    lblperfil.Text = Session["perfil"].ToString();
                    //Session["perfil"]
                    //lblnombres.Text = Session["nombres"].ToString();
                    txtcodlocal.Text = Session["codlocal"].ToString();
                    txtusuario.Text = Session["codusuario"].ToString();
                    //inicio carga menu padre
                    MENU_E obj = new MENU_E();
                    obj.codlocal = Session["codlocal"].ToString();
                    List<MENU_E> listapadre = new List<MENU_E>();
                    listapadre = MENU_R.ListaPadre(obj);
                    //fin carga menu padre

                    //inicio carga menu hijo
                    obj.codusuario = Session["codusuario"].ToString();
                    obj.codperfil = Session["codperfil"].ToString();
                    List<MENU_E> listahijo = new List<MENU_E>();
                    listahijo = MENU_R.ListaHijo(obj);
                    //fin carga menu hijo
                    StringBuilder htmlMenu = new StringBuilder();
                    //

                    for (int i = 0; i < listapadre.Count; i++)
                    {


                        int count = listahijo.Where(x => x.codmenu.StartsWith(listapadre[i].codmenu.Substring(0, 1)) && x.estado == "A").Count();
                        htmlMenu.Append("<li class='nav-item has-treeview'>");
                        htmlMenu.Append("<a href='#' class='nav-link'> ");
                        if (listapadre[i].codmenu == "A01")
                        {
                            htmlMenu.Append("<i class='icon-almacen text-info'></i>&nbsp;&nbsp;");
                        }
                        else if (listapadre[i].codmenu == "B01")
                        {
                            htmlMenu.Append("<i class='icon-compras text-info'></i>&nbsp;&nbsp;");
                        }
                        else if (listapadre[i].codmenu == "C01")
                        {
                            htmlMenu.Append("<i class='icon-archivo text-info'></i>&nbsp;&nbsp;");
                        }
                        else if (listapadre[i].codmenu == "D01")
                        {
                            htmlMenu.Append("<i class='icon-ventas text-info'></i>&nbsp;&nbsp;");
                        }
                        else if (listapadre[i].codmenu == "E01")
                        {
                            htmlMenu.Append("<i class='icon-noticia text-info'></i>&nbsp;&nbsp;");
                        }
                        else if (listapadre[i].codmenu == "F01")
                        {
                            htmlMenu.Append("<i class='icon-nuevos text-info'></i>&nbsp;&nbsp;");
                        }
                        else if (listapadre[i].codmenu == "G01")
                        {
                            htmlMenu.Append("<i class='icon-misfinanzas text-info'></i>&nbsp;&nbsp;");
                        }
                        else if (listapadre[i].codmenu == "H01")
                        {
                            htmlMenu.Append("<i class='icon-reportventas text-info'></i>&nbsp;&nbsp;");
                        }
                        else if (listapadre[i].codmenu == "I01")
                        {
                            htmlMenu.Append("<i class='icon-grafestad text-info'></i>&nbsp;&nbsp;");
                        }
                        else if (listapadre[i].codmenu == "J01")
                        {
                            htmlMenu.Append("<i class='icon-reports text-info'></i>&nbsp;&nbsp;");
                        }

                        htmlMenu.Append("<p>");
                        htmlMenu.Append(listapadre[i].nombremenu.ToString());
                        htmlMenu.Append("<i class='fas fa-angle-left right'></i>");
                        htmlMenu.Append("<span class='badge badge-info right'>" + count.ToString() + "</span>");
                        htmlMenu.Append("</p>");
                        htmlMenu.Append("</a>");
                        htmlMenu.Append("<ul class='nav nav-treeview'>");
                        //aqui lista hijo
                        //int contador = 0;
                        for (int z = 0; z <= listahijo.Count - 1; z++)
                        {
                            if (listapadre[i].codmenu.Substring(0, 1) == listahijo[z].codmenu.Substring(0, 1) && listahijo[z].estado == "A")
                            {
                                htmlMenu.Append("<li class='nav-item'>");
                                htmlMenu.Append("<a href='" + listahijo[z].url.ToString() + "' target='_blank' class='nav-link'>");
                                htmlMenu.Append("&nbsp;&nbsp;&nbsp;<i class='icon-derecha text-info'></i>&nbsp;&nbsp;");
                                htmlMenu.Append("<p>" + listahijo[z].nombremenu.ToString() + "</p>");
                                htmlMenu.Append("</a>");
                                htmlMenu.Append("</li>");
                                //contador = contador + 1;
                            }
                        }
                        //aqui fin lista hijo
                        htmlMenu.Append("</ul>");
                        htmlMenu.Append("</li>");
                    }
                    PlaceHolderMenu.Controls.Add(new Literal { Text = htmlMenu.ToString() });

                }
            }
            catch (Exception ex)
            {

                Response.Redirect("Login.aspx");
            }
            
        }

        protected void lnksalir_Click(object sender, EventArgs e)
        {
            //todas las lineas son necesarias para salir
            //añadir la libreria System.Web.Security;
            FormsAuthentication.SignOut();            
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");



        }
    }
}