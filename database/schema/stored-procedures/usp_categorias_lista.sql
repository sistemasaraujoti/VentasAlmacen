CREATE proc usp_categorias_lista
as
select codcategoria, descripcioncategoria, case when estado='A' then 'Activo' else 'Inactivo'end as estado ,
convert(char(10), fecreg,103)as xfecreg, convert(char(10), fecmod,103)as xfecmod , codusuario
from categorias order by codcategoria

GO

