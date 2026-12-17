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
    public partial class Almacenes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ListarAlmacenes();
                ListaComboEstado();
            }
        }
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaNuevoAlmacen()
        {
            List<almacen_E> lista = new List<almacen_E>();
            lista = almacen_R.ListaNuevo();
            var record = (from u in lista select u).FirstOrDefault();
            var result = JObject.FromObject(record);
            return result.ToString();

        }

        private void ListarAlmacenes()
        {
            List<almacen_E> lista = new List<almacen_E>();
            lista = almacen_R.ListaAlmacen();
            StringBuilder html = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + lista[i].codalmacen.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcion.ToString() + "</td>");
                if (lista[i].estado == "Activo")
                {
                    html.Append("<td><span class='badge badge-success'>" + lista[i].estado.ToString() + "</span></td>");
                }
                else if (lista[i].estado == "Inactivo")
                {
                    html.Append("<td><span class='badge badge-danger'>" + lista[i].estado.ToString() + "</span></td>");
                }
                html.Append("<td>" + lista[i].xfecreg.ToString() + "</td>");
                html.Append("<td>" + lista[i].xfecmod.ToString() + "</td>");
                html.Append("<td>" + lista[i].codusuario.ToString() + "</td>");
                html.Append("<td ><button type='button' class='use-address btn btn-block btn-primary btn-xs' data-toggle='modal' data-target='#modal-editar'><i class='icon-editar'></i>&nbsp; Editar</button></td>");

                html.Append("<td ><a class='use-address btn btn-block btn-outline-success btn-xs' target='_blank' href='AlmacenDetalle.aspx' ><i class='icon-database'></i>&nbsp;Detalle</a></td>");


                html.Append("</tr>");
            }
            PlaceHolderalmacen.Controls.Add(new Literal { Text = html.ToString() });
        }

        private void ListaComboEstado()
        {
            List<EstadoGeneral_E> lista = new List<EstadoGeneral_E>();
            lista = EstadoGeneral_R.ListaComboEstado();
            ddlestado.DataSource = lista;
            ddlestado.DataTextField = "nombrestado";
            ddlestado.DataValueField = "codestado";
            ddlestado.DataBind();

            ddlestadoeditar.DataSource = lista;
            ddlestadoeditar.DataTextField = "nombrestado";
            ddlestadoeditar.DataValueField = "codestado";
            ddlestadoeditar.DataBind();
        }

        protected void btnaddalmacen_Click(object sender, EventArgs e)
        {
            if (txtnombrealmacen.Text != "" && ddlestado.SelectedIndex > 0)
            {
                List<almacen_E> listalmacen = new List<almacen_E>();
                listalmacen = almacen_R.ListaAlmacen();

                almacen_E obj = new almacen_E();
                obj.codalmacen = txtcodigoalmacennuevo.Text.Trim();
                obj.descripcion = txtnombrealmacen.Text.ToUpper();
                obj.codlocal = Session["codlocal"].ToString();
                obj.estado = ddlestado.SelectedValue.ToString();
                obj.codusuario = Session["codusuario"].ToString();
                obj.fecreg = DateTime.Now;
                obj.fecmod = DateTime.Now;
                almacen_R.Agregar(obj);
                ListarAlmacenes();
                ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);
                txtnombrealmacen.Text = "";
                ddlestado.SelectedIndex = 0;

                List<almacen_E> lista = new List<almacen_E>();
                lista = almacen_R.ListaNuevo();
                lblcodigoalmacennuevo.Text = lista[0].codalmacen.ToString();
                txtcodigoalmacennuevo.Text = lista[0].codalmacen.ToString();

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                ListarAlmacenes();
                txtnombrealmacen.Text = "";
                ddlestado.SelectedIndex = 0;

                List<almacen_E> lista = new List<almacen_E>();
                lista = almacen_R.ListaNuevo();
                lblcodigoalmacennuevo.Text = lista[0].codalmacen.ToString();
                txtcodigoalmacennuevo.Text = lista[0].codalmacen.ToString();
                lblfecharegistroalmacen.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
        }

        protected void btneditalmacen_Click(object sender, EventArgs e)
        {
            if (txtnombrealmaceneditar.Text != "" && ddlestadoeditar.SelectedIndex > 0)
            {

                //validacion de esado de almacenes
                List<almacen_E> listalmacen = new List<almacen_E>();
                listalmacen = almacen_R.ListaAlmacen();

                var query = from codalmacen in listalmacen.Where(x => x.estado == "Activo")

                            select new
                            {
                                almacen = codalmacen.codalmacen


                            };
                var xcodalmacen = "";
                foreach (var Alamcen in query)
                {
                    xcodalmacen = Alamcen.almacen;
                }
                if (xcodalmacen == txtalmaceneditar.Text && ddlestadoeditar.SelectedIndex == 2)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "mWarning", "mWarning();", true);
                    ListarAlmacenes();
                }
                else
                {
                    almacen_E obj = new almacen_E();
                    obj.codalmacen = txtalmaceneditar.Text.Trim();
                    obj.descripcion = txtnombrealmaceneditar.Text.ToUpper();
                    obj.codlocal = Session["codlocal"].ToString();
                    obj.estado = ddlestadoeditar.SelectedValue.ToString();
                    obj.codusuario = Session["codusuario"].ToString();
                    //obj.fecreg = null;
                    obj.fecmod = DateTime.Now;

                    List<almacen_E> lista = new List<almacen_E>();
                    lista = almacen_R.ListaEditarAlmacen(obj);
                    ScriptManager.RegisterStartupScript(this, GetType(), "mExitoE", "mExitoE();", true);

                    lblcodalmaceneditar.Text = lista[0].codalmacen.ToString();
                    txtalmaceneditar.Text = lista[0].codalmacen.ToString();
                    txtnombrealmaceneditar.Text = lista[0].descripcion.ToString();
                    ddlestadoeditar.SelectedValue = lista[0].estado.ToString();
                    lblfecharegistroeditar.Text = lista[0].xfecreg.ToString();
                    lblfechamodificacioneditar.Text = lista[0].xfecmod.ToString();
                    ListarAlmacenes();

                }






            }
            else
            {
                string codalmacen = txtalmaceneditar.Text.Trim();
                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);

                almacen_E obj = new almacen_E();
                obj.codalmacen = codalmacen;
                List<almacen_E> lista = new List<almacen_E>();
                lista = almacen_R.ListaPorCodigo(obj);
                lblcodalmaceneditar.Text = lista[0].codalmacen.ToString();
                txtalmaceneditar.Text = lista[0].codalmacen.ToString();
                txtnombrealmaceneditar.Text = lista[0].descripcion.ToString();
                ddlestadoeditar.SelectedValue = lista[0].estado.ToString();
                lblfecharegistroeditar.Text = lista[0].xfecreg.ToString();
                lblfechamodificacioneditar.Text = lista[0].xfecmod.ToString();
                ListarAlmacenes();

            }
        }
    }
}