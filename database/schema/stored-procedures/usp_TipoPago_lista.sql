create proc [dbo].[usp_TipoPago_lista]
as
select codtipopago, descripcionTipoPago, case when estado='A' then 'Activo' else 'Inactivo'end as estado ,
convert(char(10), fecreg,103)as xfecreg, convert(char(10), fecmod,103)as xfecmod , codusuario
from TipoPago order by codtipopago

GO

