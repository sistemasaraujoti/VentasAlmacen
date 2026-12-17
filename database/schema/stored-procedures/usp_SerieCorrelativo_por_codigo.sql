CREATE proc usp_SerieCorrelativo_por_codigo
@codlocal char(2),
@codocumento char(2),
@numero_documento char(8),
@numero_serie char(3)


as
select [codocumento], [numero_serie], [numero_documento], [codlocal], [estado], [codusuario], 
convert(char(10),[fecreg],103) as xfecreg, convert(char(10),[fecmod],103)as xfecmod from SerieCorrelativo where codocumento=@codocumento
and numero_serie=@numero_serie --and numero_documento=@numero_documento
and codlocal= @codlocal

GO

