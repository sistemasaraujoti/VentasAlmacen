CREATE proc usp_clientes_lista
as
select c.[cod_cliente], c.[ruc], 
isnull(c.[paterno],'')as paterno, 
isnull(c.[materno],'')as materno,
isnull(c.[nombres],'')as nombres,
c.[razonsocial], 
isnull(c.[telefono],'')as telefono, 
isnull( c.[celular],'')as celular,
c.[codtipopersona],tp.descripcionpersona, 
isnull( c.[DNI],'')as DNI,
isnull(c.[domicilio],'')as domicilio,
isnull(c.[email],'')as email,
convert(char(10),c.[fecreg],103)as fecreg,
convert(char(10),c.[fecmod],103)as fecmod,
c.[codlocal], c.[codusuario] 
from clientes c
inner join tipopersona tp
on c.codtipopersona=tp.codpersona
order by c.[razonsocial]-- desc

GO

