CREATE proc usp_clientes_por_codigo
@cod_cliente char(11)
as

select c.[cod_cliente], c.[ruc], 
isnull(c.[paterno],'')as paterno, 
isnull(c.[materno],'')as materno,
isnull(c.[nombres],'')as nombres,
c.[razonsocial], 
isnull(c.[telefono],'')as telefono, 
isnull( c.[celular],'')as celular,
c.[codtipopersona],
isnull( c.[DNI],'')as DNI,
isnull(c.[domicilio],'')as domicilio,
isnull(c.[email],'')as email,
c.[fecreg],
c.[fecmod],
c.[codlocal], c.[codusuario] 
from clientes c where c.cod_cliente=@cod_cliente

GO

