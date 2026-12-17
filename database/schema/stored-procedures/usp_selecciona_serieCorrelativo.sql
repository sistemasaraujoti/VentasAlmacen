CREATE proc usp_selecciona_serieCorrelativo
@codocumento char(2),
@numero_serie char(3),
--@numero_documento char(8),
@codlocal char(2)
--@estado char(1)
as
declare @xnumero_correlativo char(8)

set @xnumero_correlativo =(select[numero_documento]from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie 
and codlocal=@codlocal and estado='A')

select [codocumento], [numero_serie], [numero_documento], [codlocal], [estado], [codusuario], [fecreg], [fecmod] 
from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie and codlocal=@codlocal and estado='A'
--store que llama a store para generar correlativo de documento
exec usp_genera_serieCorrelativo @codocumento,@numero_serie,@xnumero_correlativo,@codlocal

GO

