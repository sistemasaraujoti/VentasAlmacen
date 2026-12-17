CREATE proc [dbo].[usp_TipoDocumento_editar]
@codocumento char(2), 
@descripcionDocumento varchar(50), 
@codlocal char(2), 
@estado char(1),
@igv money,
@codusuario varchar(20), 
--@fecreg datetime, 
@fecmod datetime
as
update TipoDocumento set descripcionDocumento= isnull(@descripcionDocumento,descripcionDocumento),
					codlocal=ISNULL(@codlocal, codlocal),
					estado=ISNULL(@estado, estado),
					igv=isnull(@igv, igv),
					codusuario=isnull(@codusuario,codusuario),
					--fecreg=isnull(@fecreg, fecreg),
					fecmod=isnull(@fecmod,fecmod)
			where codocumento=@codocumento

			select codocumento, descripcionDocumento, [codlocal], [estado],igv, [codusuario],
			convert(char(10),fechareg,103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from  TipoDocumento where codocumento=@codocumento

GO

