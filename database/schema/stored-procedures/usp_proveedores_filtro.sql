CREATE proc usp_proveedores_filtro
@proveedor varchar(100)
as
set @proveedor=ISNULL(@proveedor,'')
select distinct top(10)
isnull(p.codproveedor,'')as codproveedor,
isnull(p.razonsocial+' '+p.codproveedor,' ')as razonsocial
from proveedores p
where p.razonsocial like ('%'+@proveedor+'%')

GO

