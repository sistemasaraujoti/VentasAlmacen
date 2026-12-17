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
    public partial class Permisos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<perfil_E> lista = new List<perfil_E>();
                lista = perfil_R.ListaPefilCombo();
                ddlperfil.DataSource = lista;
                ddlperfil.DataTextField = "descripcionperfil";
                ddlperfil.DataValueField = "codperfil";
                ddlperfil.DataBind();

                //Session["codlocal"].ToString();
                MENU_E obj = new MENU_E();
                obj.codlocal= Session["codlocal"].ToString();
                var lista_padre = MENU_R.ListaPadre(obj);
                var lista_hijo = MENU_R.ListaHijoPermisos(obj);
                for (int z = 0; z < lista_padre.Count; z++)
                {
                    TreeView1.Nodes.Add(new TreeNode(lista_padre[z].nombremenu, lista_padre[z].codmenu));
                    for (int u = 0; u <= lista_hijo.Count - 1; u++)
                    {
                        if (lista_padre[z].codmenu.Substring(0, 1) == lista_hijo[u].codmenu.Substring(0, 1))
                        {
                            TreeView1.Nodes[z].ChildNodes.Add(new TreeNode(lista_hijo[u].nombremenu, lista_hijo[u].codmenu));
                        }
                    }
                }

            }
        }
        // procedimiento CheckUncheckTreeNode para quitar el check de otod el treeview
        private void CheckUncheckTreeNode(TreeNodeCollection trNodeCollection, bool isCheck)
        {
            foreach (TreeNode trNode in trNodeCollection)
            {
                trNode.Checked = isCheck;
                if (trNode.ChildNodes.Count > 0)
                    CheckUncheckTreeNode(trNode.ChildNodes, isCheck);
            }
        }

       
        //ListaHijoPermisosActivos
        private void RecorrerNodos(TreeNode treeNode)
        {
            try
            {

              

                MENU_E obj = new MENU_E();

                obj.codperfil = ddlperfil.SelectedValue;
                obj.codlocal= Session["codlocal"].ToString();
                List<MENU_E> lista = new List<MENU_E>();
                lista = MENU_R.ListaHijoPermisosActivos(obj);
                //Si el nodo que recibimos tiene hijos se recorrerá
                //para luego verificar si esta o no checado
                foreach (TreeNode tn in treeNode.ChildNodes)
                {
                    //Se Verifica si esta marcado...
                    //if (tn.Checked == true)
                    //{
                    //    //Si esta marcado mostramos el texto del nodo
                    //    MessageBox.Show(tb.Text);
                    //}
                    //Ahora hago verificacion a los hijos del nodo actual
                    //Esta iteración no acabara hasta llegar al ultimo nodo principal
                    //string valor = tn.Value;
                    for (int i = 0; i <= lista.Count - 1; i++)
                    {
                        if (lista[i].codmenu == tn.Value)
                        {
                            tn.Checked = true;
                        }

                        //RecorrerNodos(tn);
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
            }
        }

        protected void lnkguardarpermisos_Click(object sender, EventArgs e)
        {
            {
                TreeNodeCollection nodes = TreeView1.Nodes;
                //Se recorren los nodos principales

                foreach (TreeNode n in nodes)
                {
                    //Se Declara un metodo para que recorra los hijos de los principales
                    //Y los hijos de los hijos....Recorrido Total en pocas palabras
                    //Para ello se envía el nodo actual para evaluar si tiene hijos
                    RecorrerNodosGuardar(n);
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "mExito", "mExito();", true);
            }
        }
        private void RecorrerNodosGuardar(TreeNode treeNode)
        {
            try
            {

                //Si el nodo que recibimos tiene hijos se recorrerá
                //para luego verificar si esta o no checado
                foreach (TreeNode tn in treeNode.ChildNodes)
                {
                    //Se Verifica si esta marcado...
                   

                    MENU_E obj = new MENU_E();

                    obj.codperfil = ddlperfil.SelectedValue.ToString();
                    if (tn.Checked == true)
                    {
                        obj.estado = "A";

                    }
                    else
                    {
                        obj.estado = "I";
                    }
                    obj.codusuario = Session["codusuario"].ToString();
                    obj.codmenu = tn.Value;
                    obj.codlocal= Session["codlocal"].ToString();
                    MENU_R.Editar(obj);
                    //Ahora hago verificacion a los hijos del nodo actual
                    //Esta iteración no acabara hasta llegar al ultimo nodo principal
                    //RecorrerNodosGuardar(tn);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void ddlperfil_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckUncheckTreeNode(TreeView1.Nodes, false);

            //marcar nodos segun colaborador
            {
                TreeNodeCollection nodes = TreeView1.Nodes;
                //Se recorren los nodos principales

                foreach (TreeNode n in nodes)
                {
                    //Se Declara un metodo para que recorra los hijos de los principales
                    //Y los hijos de los hijos....Recorrido Total en pocas palabras
                    //Para ello se envía el nodo actual para evaluar si tiene hijos
                    RecorrerNodos(n);
                }
            }
        }
    }
}