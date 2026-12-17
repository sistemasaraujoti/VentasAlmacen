create proc usp_SerieCorrelativo_lista
as
select c.[codocumento],t.descripcionDocumento, c.[numero_serie], c.[numero_documento], 
 case when c.[estado]='A' then 'Activo' else 'Inactivo'end as estado, c.[codusuario],c.[codlocal], convert(char(10),c.[fecreg],103)as xfecreg,
convert(char(10),c.[fecmod],103)as xfecmod
from SerieCorrelativo c
inner join TipoDocumento t
on c.codocumento=t.codocumento
order by c.codocumento,c.fecreg

GO

