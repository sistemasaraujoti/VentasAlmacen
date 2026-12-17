CREATE proc usp_proveedores_consultar_por_ruc
@ruc varchar(11)
as
select isnull(p.[codproveedor],'')as codproveedor, isnull(p.[razonsocial],'')as razonsocial, isnull(p.[direccion],'')as direccion, 
	   isnull(p.[ruc],'')as ruc, isnull(p.[telefono],'')as telefono, isnull(p.[paterno],'')as paterno,isnull(p.[materno],'')as materno,
	   isnull(p.[nombre],'')as nombre, isnull(p.[codpersona],'')codpersona, isnull(p.[codlocal],'')as codlocal, isnull(p.[correo],'')as correo,
	   isnull(p.[codusuario],'')as codusuario, p.[fecreg], p.[fecmod],tp.descripcionpersona from proveedores p
	   inner join tipopersona tp
	   on p.codpersona=tp.codpersona
	   	   where ruc=@ruc

GO

