using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using CapaEntidades;
using CapaReglas;
using Newtonsoft.Json.Linq;
using System.Text;
using BarcodeLib;
namespace CapaWeb
{
    public partial class Proveedores : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ListaProveedores();
                ListaComboTipoPersona();
            }
        }
 
        private void ListaComboTipoPersona() {
            List<tipopersona_E> lista = new List<tipopersona_E>();
            lista = tipopersona_R.ListaCombo();
            ddltipopersona.DataSource = lista;
            ddltipopersona.DataTextField = "descripcionpersona";
            ddltipopersona.DataValueField = "codpersona";
            ddltipopersona.DataBind();

            ddltipopersonaEditar.DataSource = lista;
            ddltipopersonaEditar.DataTextField = "descripcionpersona";
            ddltipopersonaEditar.DataValueField = "codpersona";
            ddltipopersonaEditar.DataBind();

        }
        private void ListaProveedores()
        {
            List<proveedores_E> lista = new List<proveedores_E>();
            lista = proveedores_R.Lista();
            StringBuilder html = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + lista[i].codproveedor.ToString() + "</td>");
                html.Append("<td>" + lista[i].razonsocial.ToString() + "</td>");
                html.Append("<td>" + lista[i].xfecreg.ToString() + "</td>");
                html.Append("<td>" + lista[i].telefono.ToString() + "</td>");
                html.Append("<td>" + lista[i].correo.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionpersona.ToString() + "</td>");
                html.Append("<td style='display:none'>" + lista[i].direccion.ToString() + "</td>");
                html.Append("<td style='display:none'>" + lista[i].paterno.ToString() + "</td>");
                html.Append("<td style='display:none'>" + lista[i].materno.ToString() + "</td>");
                html.Append("<td style='display:none'>" + lista[i].nombre.ToString() + "</td>");
                html.Append("<td style='display:none'>" + lista[i].codpersona.ToString() + "</td>");
                html.Append("<td>" +
                  "<button type='button' class='use-address btn btn-block btn-primary btn-xs' data-toggle='modal' data-target='#modal-default-editar'><i class='icon-editar'></i>&nbsp; Editar</button>" +
                  "</td>");              
                html.Append("</tr>");
            }
            PlaceHolderProveedores.Controls.Add(new Literal { Text = html.ToString() });
        }

        protected void btnguardarproveedores_Click(object sender, EventArgs e)
        {
            
            if (txtnombrerazonsocial.Text == "" || txtrucproveedores.Text == "" || ddltipopersona.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mWarning", "mWarning();", true);
            }
            else
            {




                proveedores_E obj = new proveedores_E();
                obj.codproveedor = txtrucproveedores.Text.Trim();
                obj.razonsocial = txtnombrerazonsocial.Text.Trim();
                obj.direccion = txtdireccionproveedores.Text.Trim();
                obj.ruc = txtrucproveedores.Text.Trim();
                obj.telefono = txtelefonoproveedores.Text.Trim();
                obj.paterno = txtpaternoproveedores.Text.Trim();
                obj.materno = txtmaternoproveedores.Text.Trim();
                obj.nombre = txtnompreproveedor.Text.Trim();
                obj.codpersona = ddltipopersona.SelectedValue.ToString();
                obj.codlocal = Session["codlocal"].ToString();
                obj.correo = txtcorreoproveedores.Text.Trim();
                obj.codusuario = Session["codusuario"].ToString();
                obj.fecreg = DateTime.Now;
                obj.fecmod = DateTime.Now;

                List<proveedores_E> lista = new List<proveedores_E>();
                lista = proveedores_R.ListaPorCodigo(obj);

                if (lista.Count >= 1)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "mWarning2", "mWarning2();", true);
                    ListaProveedores();
               
                    //Response.Redirect("Proveedores.aspx");
                }
                else
                {
                    proveedores_R.Agregar(obj);
                    ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);
                    ListaProveedores();
                    txtrucproveedores.Text = "";
                    txtnombrerazonsocial.Text = "";
                    txtdireccionproveedores.Text = "";
                    txtrucproveedores.Text = "";
                    txtelefonoproveedores.Text = "";
                    txtpaternoproveedores.Text = "";
                    txtmaternoproveedores.Text = "";
                    txtnompreproveedor.Text = "";
                    ddltipopersona.SelectedIndex = 0;
                    txtcorreoproveedores.Text = "";
                   
                }


                

                //txtnombrerazonsocial.Focus();
            }
            ListaProveedores();
        }

        protected void btnproveedoresEditar_Click(object sender, EventArgs e)
        {
            if (txtnombrerazonsocialEditar.Text == "" || txtrucproveedoresEditar.Text == "" || ddltipopersonaEditar.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mWarning", "mWarning();", true);
                ListaProveedores();
            }
            else
            {
                proveedores_E obj = new proveedores_E();
                obj.xcodproveedor = txtcodproveedorEditar.Text.Trim();
                obj.codproveedor = txtrucproveedoresEditar.Text.Trim();
                obj.razonsocial = txtnombrerazonsocialEditar.Text.Trim();
                obj.direccion = txtdireccionproveedoresEditar.Text.Trim();
                obj.ruc = txtrucproveedoresEditar.Text.Trim();
                obj.telefono = txtelefonoproveedoresEditar.Text.Trim();
                obj.paterno = txtpaternoproveedoresEditar.Text.Trim();
                obj.materno = txtmaternoproveedoresEditar.Text.Trim();
                obj.nombre = txtnompreproveedorEditar.Text.Trim();
                obj.codpersona = ddltipopersonaEditar.SelectedValue.ToString();
                obj.codlocal = Session["codlocal"].ToString();
                obj.correo = txtcorreoproveedoresEditar.Text.Trim();
                obj.codusuario = Session["codusuario"].ToString();
                //obj.fecreg = DateTime.Now;
                obj.fecmod = DateTime.Now;
                List<proveedores_E> lista = new List<proveedores_E>();
                lista = proveedores_R.ListaEditar(obj);
                ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);

                txtcodproveedorEditar.Text = lista[0].codproveedor.ToString();
                txtrucproveedoresEditar.Text = lista[0].codproveedor.ToString();
                txtnombrerazonsocialEditar.Text= lista[0].razonsocial.ToString();
                txtdireccionproveedoresEditar.Text= lista[0].direccion.ToString();
                txtelefonoproveedoresEditar.Text= lista[0].telefono.ToString();
                txtpaternoproveedoresEditar.Text= lista[0].paterno.ToString();
                txtmaternoproveedoresEditar.Text = lista[0].materno.ToString();
                txtnompreproveedorEditar.Text = lista[0].nombre.ToString();
                ddltipopersonaEditar.SelectedValue= lista[0].codpersona.ToString();
                txtcorreoproveedoresEditar.Text= lista[0].correo.ToString();
                ListaProveedores();
            }
        }
    }
}