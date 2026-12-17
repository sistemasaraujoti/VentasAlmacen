CREATE proc usp_SerieCorrelativo_actualizar
@codocumento char(2),
@numero_serie char(3),
@numero_seriex char(3),
@numero_documento char(8),
@codlocal char(2),
@estado char(1),
@codusuario char(8),
@fecreg datetime,
@fecmod datetime
 as

 if(@estado='A')
 begin
 update SerieCorrelativo set estado='I' where codocumento=@codocumento and numero_serie<>@numero_serie
 
update SerieCorrelativo set
numero_serie=ISNULL( @numero_serie,numero_serie),
numero_documento=isnull(@numero_documento,numero_documento),
estado = ISNULL(@estado , estado),
codusuario = ISNULL(@codusuario , codusuario),
fecreg = ISNULL(@fecreg , fecreg),
fecmod = ISNULL(@fecmod , fecmod)
where
codlocal = @codlocal and 
codocumento = @codocumento and 
--numero_documento = @numero_documento and 
numero_serie = @numero_seriex 
end
else
begin
update SerieCorrelativo set
numero_serie=ISNULL( @numero_serie,numero_serie),
numero_documento=isnull(@numero_documento,numero_documento),
estado = ISNULL(@estado , estado),
codusuario = ISNULL(@codusuario , codusuario),
fecreg = ISNULL(@fecreg , fecreg),
fecmod = ISNULL(@fecmod , fecmod)
where
codlocal = @codlocal and 
codocumento = @codocumento and 
--numero_documento = @numero_documento and 
numero_serie = @numero_seriex 
end

GO

