using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaEntidades;
using CapaReglas;
using Newtonsoft.Json.Linq;
using System.Text;
using BarcodeLib;

namespace CapaWeb
{
    public partial class Clientes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ListaComboTopoPersona();
                ListaClientes();
            }
        }
        private void ListaComboTopoPersona()
        {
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
        private void ListaClientes()
        {
            List<clientes_E> lista = new List<clientes_E>();
            lista = clientes_R.Lista();
            StringBuilder html = new StringBuilder();
            StringBuilder html2 = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td style='display: none;'>" + lista[i].cod_cliente.ToString() + "</td>");
                html.Append("<td>" + lista[i].ruc.ToString() + "</td>");
                html.Append("<td>" + lista[i].paterno.ToString() + "</td>");
                html.Append("<td>" + lista[i].materno.ToString() + "</td>");
                html.Append("<td>" + lista[i].nombres.ToString() + "</td>");
                html.Append("<td>" + lista[i].razonsocial.ToUpper() + "</td>");
                html.Append("<td>" + lista[i].telefono.ToString() + "</td>");
                html.Append("<td>" + lista[i].celular.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].descripcionpersona.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].domicilio.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].DNI.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].email.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].xfecreg.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].xfecmod.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].codtipopersona.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].codlocal.ToString() + "</td>");
                html.Append("<td style='display: none;'>" + lista[i].codusuario.ToString() + "</td>");
                html.Append("<td ><button type='button' class='use-address btn btn-block btn-primary btn-xs' data-toggle='modal' data-target='#modal-editar'><i class='icon-editar'></i>&nbsp; Editar</button></td>");
                html.Append("</tr>");
                //TABLA ADICIONAL PARA DESCARGAR
                html2.Append("<tr>");
                html2.Append("<td>" + lista[i].ruc.ToString() + "</td>");
                html2.Append("<td>" + lista[i].paterno.ToString() + "</td>");
                html2.Append("<td>" + lista[i].materno.ToString() + "</td>");
                html2.Append("<td>" + lista[i].nombres.ToString() + "</td>");
                html2.Append("<td>" + lista[i].razonsocial.ToUpper() + "</td>");
                html2.Append("<td>" + lista[i].telefono.ToString() + "</td>");
                html2.Append("<td>" + lista[i].celular.ToString() + "</td>");
                html2.Append("</tr>");
            }
            PlaceHolderClientes.Controls.Add(new Literal { Text = html.ToString() });
            PlaceHolderClientes2.Controls.Add(new Literal { Text = html2.ToString() });

        }

        protected void btnguardarClientes_Click(object sender, EventArgs e)
        {


            int cantidadcaracteres = txtruccliente.Text.Length;

            if(cantidadcaracteres != 11)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mErrorCount", "mErrorCount();", true);
                ListaClientes();
            }
            else
            {
                clientes_E obj = new clientes_E();
                obj.cod_cliente = txtruccliente.Text.Trim();
                List<clientes_E> listacodigo = new List<clientes_E>();
                listacodigo = clientes_R.ListaPorCodigo(obj);

                if (listacodigo.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "mErrorKey", "mErrorKey();", true);
                    ListaClientes();
                }
                else
                {
                    if (txtruccliente.Text != "" && ddltipopersona.SelectedIndex > 0 && txtrazonsocialclientes.Text != "")
                    {

                        obj.ruc = txtruccliente.Text.Trim();
                        obj.paterno = txtpaternoclientes.Text.Trim();
                        obj.materno = txtmaternoclientes.Text.Trim();
                        obj.nombres = txtnombresclientes.Text.Trim();
                        obj.razonsocial = txtrazonsocialclientes.Text.Trim();
                        obj.telefono = txttelefonoclientes.Text.Trim();
                        obj.celular = txtcelularclientes.Text.Trim();
                        obj.codtipopersona = ddltipopersona.SelectedValue.ToString();
                        obj.DNI = txtdniclientes.Text.Trim();
                        obj.domicilio = txtdomicilioclientes.Text.Trim();
                        obj.email = txtemailclientes.Text.Trim();
                        obj.fecreg = DateTime.Now;
                        obj.fecmod = DateTime.Now;
                        obj.codlocal = Session["codlocal"].ToString();
                        obj.codusuario = Session["codusuario"].ToString();
                        clientes_R.Agregar(obj);
                        ListaClientes();
                        ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);
                        txtruccliente.Text = "";
                        txtruccliente.Text = "";
                        txtpaternoclientes.Text = "";
                        txtmaternoclientes.Text = "";
                        txtnombresclientes.Text = "";
                        txtrazonsocialclientes.Text = "";
                        txttelefonoclientes.Text = "";
                        txtcelularclientes.Text = "";
                        ddltipopersona.SelectedIndex = 0;
                        txtdniclientes.Text = "";
                        txtdomicilioclientes.Text = "";
                        txtemailclientes.Text = "";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                    }
                }
            }

        }

        protected void btneditarCliente_Click(object sender, EventArgs e)
        {
            int cantidadcaracteres = txtrucclienteEditar.Text.Length;

            if (cantidadcaracteres != 11)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mErrorCount", "mErrorCount();", true);
                ListaClientes();
            }
            else
            {
                clientes_E obj = new clientes_E();
                obj.cod_cliente = txtcodigoclienteditar.Text.Trim();
                List<clientes_E> listacodigo = new List<clientes_E>();
                listacodigo = clientes_R.ListaPorCodigo(obj);

                if (listacodigo.Count > 0)
                {
                    if (txtrucclienteEditar.Text != "" && ddltipopersonaEditar.SelectedIndex > 0 && txtrazonsocialclientesEditar.Text != "")
                    {
                        obj.cod_cliente= txtrucclienteEditar.Text.Trim();
                        obj.xcod_cliente = txtcodigoclienteditar.Text.Trim();
                        obj.ruc = txtrucclienteEditar.Text.Trim();
                        obj.paterno = txtpaternoclientesEditar.Text.Trim();
                        obj.materno = txtmaternoclientesEditar.Text.Trim();
                        obj.nombres = txtnombresclientesEditar.Text.Trim();
                        obj.razonsocial = txtrazonsocialclientesEditar.Text.Trim();
                        obj.telefono = txttelefonoclientesEditar.Text.Trim();
                        obj.celular = txtcelularclientesEditar.Text.Trim();
                        obj.codtipopersona = ddltipopersonaEditar.SelectedValue.ToString();
                        obj.DNI = txtdniclientesEditar.Text.Trim();
                        obj.domicilio = txtdomicilioclientesEditar.Text.Trim();
                        obj.email = txtemailclientesEditar.Text.Trim();
                        //obj.fecreg = DateTime.Now;
                        obj.fecmod = DateTime.Now;
                        obj.codlocal = Session["codlocal"].ToString();
                        obj.codusuario = Session["codusuario"].ToString();
                        clientes_R.Editar(obj);
                        ListaClientes();
                        ScriptManager.RegisterStartupScript(this, GetType(), "mExitoE", "mExitoE();", true);
                        txtrucclienteEditar.Text = "";
                        txtcodigoclienteditar.Text = "";
                        txtpaternoclientesEditar.Text = "";
                        txtmaternoclientesEditar.Text = "";
                        txtnombresclientesEditar.Text = "";
                        txtrazonsocialclientesEditar.Text = "";
                        txttelefonoclientesEditar.Text = "";
                        txtcelularclientesEditar.Text = "";
                        ddltipopersonaEditar.SelectedIndex = 0;
                        txtdniclientesEditar.Text = "";
                        txtdomicilioclientesEditar.Text = "";
                        txtemailclientesEditar.Text = "";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                        ListaClientes();
                    }
                   
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "mErrorKey", "mErrorKey();", true);
                    ListaClientes();
                }
            }
        }
    }
}