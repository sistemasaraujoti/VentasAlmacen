CREATE proc [dbo].[usp_TipoDocumento_lista]
as
select codocumento, descripcionDocumento, case when estado='A' then 'Activo' else 'Inactivo'end as estado ,isnull(igv,'')as igv,
convert(char(10), fechareg,103)as xfecreg, convert(char(10), fecmod,103)as xfecmod , codusuario
from TipoDocumento order by codocumento

GO

