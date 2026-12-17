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

namespace CapaWeb
{
    public partial class AlmacenDetalle : System.Web.UI.Page
    {
        //protected void Page_PreLoad(object sender, EventArgs e)
        //{
        //    Label1.Text = txtcodigoalmacenX.Text;
        //}
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }
        [WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static string ListaPorAlamcen(AlmacenDetalle_E obj)
        {
            List<AlmacenDetalle_E> lista = new List<AlmacenDetalle_E>();
            lista = AlmacenDetalle_R.ListaPorCodigoAlmacenDetalle(obj);
            string strserialize = Newtonsoft.Json.JsonConvert.SerializeObject(lista);
            return strserialize.ToString();
        }
    }
}