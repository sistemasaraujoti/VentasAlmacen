using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaEntidades;
using CapaReglas;

namespace CapaWeb
{
    public partial class AbrirNuevoInventario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<Inventario_E> lista = new List<Inventario_E>();
                lista = Inventario_R.GenerarInventarioDiario();
                lblfecha.Text= DateTime.Today.ToShortDateString();

            }
        }
    }
}