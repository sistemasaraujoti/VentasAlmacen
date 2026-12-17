
CREATE proc usp_catrgorias_editar
@codcategoria char(3), 
@descripcioncategoria varchar(50), 
@codlocal char(2), 
@estado char(1), 
@codusuario varchar(20), 
--@fecreg datetime, 
@fecmod datetime
as
update categorias set descripcioncategoria= isnull(@descripcioncategoria,descripcioncategoria),
					codlocal=ISNULL(@codlocal, codlocal),
					estado=ISNULL(@estado, estado),
					codusuario=isnull(@codusuario,codusuario),
					--fecreg=isnull(@fecreg, fecreg),
					fecmod=isnull(@fecmod,fecmod)
			where codcategoria=@codcategoria

			select [codcategoria], [descripcioncategoria], [codlocal], [estado], [codusuario],
			convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from  categorias where codcategoria=@codcategoria

GO

