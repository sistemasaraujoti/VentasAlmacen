create proc [dbo].[usp_UnidadMedida_lista]
as
select codunidad, descripcionunidadmedida, case when estado='A' then 'Activo' else 'Inactivo'end as estado ,
convert(char(10), fecreg,103)as xfecreg, convert(char(10), fecmod,103)as xfecmod , codusuario
from UnidadMedida order by codunidad

GO

