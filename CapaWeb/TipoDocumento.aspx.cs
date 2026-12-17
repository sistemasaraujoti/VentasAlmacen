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
    public partial class TipoDocumento : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ListarTipoDocumentos();
                ListaComboEstado();
            }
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
        private void ListarTipoDocumentos()
        {
            List<TipoDocumento_E> lista = new List<TipoDocumento_E>();
            lista = TipoDocumento_R.ListaTipoDocumento();
            StringBuilder html = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                html.Append("<tr>");
                html.Append("<td>" + lista[i].codocumento.ToString() + "</td>");
                html.Append("<td>" + lista[i].descripcionDocumento.ToString() + "</td>");
                if (lista[i].estado == "Activo")
                {
                    html.Append("<td><span class='badge badge-success'>" + lista[i].estado.ToString() + "</span></td>");
                }
                else if (lista[i].estado == "Inactivo")
                {
                    html.Append("<td><span class='badge badge-danger'>" + lista[i].estado.ToString() + "</span></td>");
                }
                html.Append("<td>" + lista[i].igv.ToString("N2") + "</td>");
                html.Append("<td>" + lista[i].xfecreg.ToString() + "</td>");
                html.Append("<td>" + lista[i].xfecmod.ToString() + "</td>");
                html.Append("<td>" + lista[i].codusuario.ToString() + "</td>");
                html.Append("<td ><button type='button' class='use-address btn btn-block btn-primary btn-xs' data-toggle='modal' data-target='#modal-editar'><i class='icon-editar'></i>&nbsp; Editar</button></td>");
                html.Append("</tr>");
            }
            PlaceHolderTipoDocumento.Controls.Add(new Literal { Text = html.ToString() });
        }

        protected void btnaddTipoDocumento_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtcodigoTipoDocumentonuevo.Text != "" && ddlestado.SelectedIndex > 0 && txtnombreTipoDocumento.Text != "")
                {
                    TipoDocumento_E obj = new TipoDocumento_E();
                    obj.codocumento = txtcodigoTipoDocumentonuevo.Text.Trim();
                    obj.descripcionDocumento = txtnombreTipoDocumento.Text.Trim();
                    obj.estado = ddlestado.SelectedValue.ToString();
                    if (txtigv.Text == "")
                    {
                        obj.igv = 0;
                    }
                    else
                    {
                        obj.igv = decimal.Parse(txtigv.Text.Trim());
                    }

                    obj.codlocal = Session["codlocal"].ToString();
                    obj.fechareg = DateTime.Now;
                    obj.fecmod = DateTime.Now;
                    obj.codusuario = Session["codusuario"].ToString();
                    TipoDocumento_R.Agregar(obj);
                    ListarTipoDocumentos();
                    ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);
                    txtnombreTipoDocumento.Text = "";
                    ddlestado.SelectedIndex = 0;
                    txtcodigoTipoDocumentonuevo.Text = "";
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                    ListarTipoDocumentos();
                    txtcodigoTipoDocumentonuevo.Text = "";
                    txtnombreTipoDocumento.Text = "";
                    ddlestado.SelectedIndex = 0;
                    lblfecharegistroTipoDocumento.Text = DateTime.Now.ToString("dd/MM/yyyy");
                }
            }
            catch (Exception)
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);
                ListarTipoDocumentos();
            }

            
        }

        protected void btneditTipoDocumento_Click(object sender, EventArgs e)
        {
            
                if (txtTipoDocumentoeditar.Text != "" && ddlestadoeditar.SelectedIndex > 0 && txtnombreTipoDocumentoeditar.Text != "")
                {
                    TipoDocumento_E obj = new TipoDocumento_E();
                    obj.codocumento = txtTipoDocumentoeditar.Text.Trim();
                    obj.descripcionDocumento = txtnombreTipoDocumentoeditar.Text.Trim();
                    obj.estado = ddlestadoeditar.SelectedValue.ToString();
                    if (txtigveditar.Text == "")
                    {
                        obj.igv = 0;
                    }
                    else
                    {
                        obj.igv = decimal.Parse(txtigveditar.Text.Trim());
                    }

                    obj.codlocal = Session["codlocal"].ToString();
                    //obj.fechareg = DateTime.Now;
                    obj.fecmod = DateTime.Now;
                    obj.codusuario = Session["codusuario"].ToString();
                    List<TipoDocumento_E> lista = new List<TipoDocumento_E>();
                    lista = TipoDocumento_R.ListaEditarTipoDocumentoEditar(obj);
                    ScriptManager.RegisterStartupScript(this, GetType(), "mExitoE", "mExitoE();", true);

                    txtTipoDocumentoeditar.Text = lista[0].codocumento.ToString();
                    txtnombreTipoDocumentoeditar.Text= lista[0].descripcionDocumento.ToString();
                    ddlestadoeditar.SelectedValue = lista[0].estado.ToString();
                    txtigveditar.Text= lista[0].igv.ToString("N2");
                    lblfechamodificacioneditar.Text= lista[0].xfecmod.ToString();
                    ListarTipoDocumentos();
                }
                else
                {
                    string codtipodocumento = txtTipoDocumentoeditar.Text.Trim();
                    ScriptManager.RegisterStartupScript(this, GetType(), "mError", "mError();", true);

                    TipoDocumento_E obj = new TipoDocumento_E();
                    obj.codocumento = codtipodocumento;
                    List<TipoDocumento_E> lista = new List<TipoDocumento_E>();
                    lista = TipoDocumento_R.ListaPorCodigo(obj);
                    txtTipoDocumentoeditar.Text = lista[0].codocumento.ToString();
                    txtnombreTipoDocumentoeditar.Text = lista[0].descripcionDocumento.ToString();
                    ddlestadoeditar.SelectedValue = lista[0].estado.ToString();
                    txtigveditar.Text = lista[0].igv.ToString("N2");
                    lblfechamodificacioneditar.Text = lista[0].xfecmod.ToString();
                    ListarTipoDocumentos();
                }
            
        }
    }
}