create proc [dbo].[usp_almacen_lista]
as
select codalmacen, descripcion, case when estado='A' then 'Activo' else 'Inactivo'end as estado ,
convert(char(10), fecreg,103)as xfecreg, convert(char(10), fecmod,103)as xfecmod , codusuario
from almacen order by codalmacen

GO

