CREATE proc usp_SerieCorrelativo_insertar
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codlocal char(2),
@estado char(1),
@codusuario char(8),
@fecreg datetime,
@fecmod datetime
 as

 if(@estado='A')
 begin

insert into SerieCorrelativo(codocumento ,numero_serie ,numero_documento ,codlocal ,estado ,codusuario ,fecreg ,fecmod )
 values
(@codocumento ,@numero_serie ,@numero_documento ,@codlocal ,@estado ,@codusuario ,@fecreg ,@fecmod )

update SerieCorrelativo set estado='I'where codocumento=@codocumento and numero_serie<>@numero_serie
end
else
begin

insert into SerieCorrelativo(codocumento ,numero_serie ,numero_documento ,codlocal ,estado ,codusuario ,fecreg ,fecmod )
 values
(@codocumento ,@numero_serie ,@numero_documento ,@codlocal ,@estado ,@codusuario ,@fecreg ,@fecmod )

end

GO

