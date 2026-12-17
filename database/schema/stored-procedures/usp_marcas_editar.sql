			CREATE proc [dbo].[usp_marcas_editar]
@codmarca char(4), 
@descripcionmarca varchar(50), 
@codlocal char(2), 
@estado char(1), 
@codusuario varchar(20), 
--@fecreg datetime, 
@fecmod datetime
as
update marcas set descripcionmarca= isnull(@descripcionmarca,descripcionmarca),
					codlocal=ISNULL(@codlocal, codlocal),
					estado=ISNULL(@estado, estado),
					codusuario=isnull(@codusuario,codusuario),
					--fecreg=isnull(@fecreg, fecreg),
					fecmod=isnull(@fecmod,fecmod)
			where codmarca=@codmarca

			select [codmarca], [descripcionmarca], [codlocal], [estado], [codusuario],
			convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from  marcas where codmarca=@codmarca

GO

