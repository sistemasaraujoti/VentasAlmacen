create proc usp_SerieCorrelativo_por_Serie
@codocumento char(2),
@numero_serie char(3),
@codlocal char(2)
as
select [codocumento], [numero_serie], [numero_documento], [codlocal], [estado], [codusuario], [fecreg], [fecmod] 
from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie and codlocal=@codlocal

GO

