create proc [dbo].[usp_marcas_lista]
as
select codmarca, descripcionmarca, case when estado='A' then 'Activo' else 'Inactivo'end as estado ,
convert(char(10), fecreg,103)as xfecreg, convert(char(10), fecmod,103)as xfecmod , codusuario
from marcas order by codmarca

GO

