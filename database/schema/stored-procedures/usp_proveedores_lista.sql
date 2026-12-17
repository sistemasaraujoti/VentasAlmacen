create proc usp_proveedores_lista
			as
			select p.[codproveedor],p.[razonsocial],convert(char(10), p.[fecreg],103)as xfecreg ,p.[telefono], p.[correo],tp.descripcionpersona,
			p.[direccion], p.[ruc],  p.[paterno], p.[materno], p.[nombre], p.[codpersona], p.[codlocal], p.[codusuario], p.[fecmod] from proveedores p
			inner join tipopersona tp
			on p.codpersona=tp.codpersona order by p.fecreg

GO

