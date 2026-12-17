using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Text;
using CapaEntidades;
using CapaReglas;

namespace CapaWeb
{
    [ServiceContract(Namespace = "")]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    public class ServiceVentas
    {

        //[OperationContract]

        //public List<string> GetClientes(string term)
        //{
        //    List<string> titleArList = new List<string>();
        //    Cliente_E xcliente = new Cliente_E();
        //    xcliente.cliente = term;
        //    List<Cliente_E> lista = new List<Cliente_E>();
        //    lista = Cliente_R.ListaClienteFiltro(xcliente);
        //    for (int x = 0; x <= lista.Count - 1; x++)
        //    {
        //        titleArList.Add(lista[x].cliente);
        //    }
        //    return titleArList;

        //}
        [OperationContract]
        public List<string> GetProductos(string term)
        {
            List<string> titleArList = new List<string>();
            productos_E xproducto = new productos_E();
            xproducto.producto = term;
            List<productos_E> lista = new List<productos_E>();
            lista = productos_R.ProductosFiltroCompra(xproducto);
            for (int x = 0; x <= lista.Count - 1; x++)
            {
                titleArList.Add(lista[x].producto);
            }
            return titleArList;

        }

        [OperationContract]
        public List<string> GetVentas(string term)
        {
            List<string> titleArList = new List<string>();
            productos_E xproducto = new productos_E();
            xproducto.producto = term;
            List<productos_E> lista = new List<productos_E>();
            lista = productos_R.ProductosFiltroVenta(xproducto);
            for (int x = 0; x <= lista.Count - 1; x++)
            {
                titleArList.Add(lista[x].producto);
            }
            return titleArList;
        }

        [OperationContract]
        public List<string> GetProveedores(string term)
        {
            List<string> titleArList = new List<string>();
            proveedores_E xproveedor = new proveedores_E();
            xproveedor.proveedor = term;
            List<proveedores_E> lista = new List<proveedores_E>();
            lista = proveedores_R.ProveedoesFiltro(xproveedor);
            for (int x = 0; x <= lista.Count - 1; x++)
            {
                titleArList.Add(lista[x].razonsocial);
            }
            return titleArList;

        }

        //servicio clientes
        [OperationContract]
        public List<string> GetClientes(string term)
        {
            List<string> titleArList = new List<string>();
            clientes_E xclientes = new clientes_E();
            xclientes.cliente = term;
            List<clientes_E> lista = new List<clientes_E>();
            lista = clientes_R.ClientesFiltro(xclientes);
            for (int x = 0; x <= lista.Count - 1; x++)
            {
                titleArList.Add(lista[x].cliente);
            }
            return titleArList;
        }

        // Agregue aquí más operaciones y márquelas con [OperationContract]
    }
}
