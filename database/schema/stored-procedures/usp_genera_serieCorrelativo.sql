CREATE proc usp_genera_serieCorrelativo
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codlocal char(2)
as
declare @xnumero_documento int

declare @_codocumento char(2)
declare @_numero_serie char(3)
declare @_numero_documento char(8)
declare @_codlocal char(2)

set @_codocumento=(select codocumento from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie and numero_documento=@numero_documento and codlocal=@codlocal)
set @_numero_serie=(select numero_serie from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie and numero_documento=@numero_documento and codlocal=@codlocal)
set @_codlocal=(select codlocal from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie and numero_documento=@numero_documento and codlocal=@codlocal)

set @xnumero_documento= CONVERT(int,(select numero_documento from SerieCorrelativo where codocumento=@codocumento and numero_serie=@numero_serie and numero_documento=@numero_documento and codlocal=@codlocal))

set @xnumero_documento+=1

update SerieCorrelativo set numero_documento=RIGHT(('0000000'+cast(@xnumero_documento as varchar(8))),8) where @codocumento=@_codocumento and numero_serie=@_numero_serie
																											and codlocal=@_codlocal

GO

