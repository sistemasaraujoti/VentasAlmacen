CREATE proc usp_clientes_filtro
@cliente varchar(100)
as
set @cliente=ISNULL(@cliente,'')
select distinct top(10)
isnull(c.cod_cliente,'')as cod_cliente,
isnull(c.razonsocial+' '+c.cod_cliente,'')as cliente
from clientes c
where c.razonsocial like ('%'+@cliente+'%')

GO

