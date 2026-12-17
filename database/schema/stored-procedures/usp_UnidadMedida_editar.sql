create proc [dbo].[usp_UnidadMedida_editar]
@codunidad char(3), 
@descripcionunidadmedida varchar(50), 
@codlocal char(2), 
@estado char(1), 
@codusuario varchar(20), 
--@fecreg datetime, 
@fecmod datetime
as
update UnidadMedida set descripcionunidadmedida= isnull(@descripcionunidadmedida,descripcionunidadmedida),
					codlocal=ISNULL(@codlocal, codlocal),
					estado=ISNULL(@estado, estado),
					codusuario=isnull(@codusuario,codusuario),
					--fecreg=isnull(@fecreg, fecreg),
					fecmod=isnull(@fecmod,fecmod)
			where codunidad=@codunidad

			select [codunidad], [descripcionunidadmedida], [codlocal], [estado], [codusuario],
			convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from  UnidadMedida where codunidad=@codunidad

GO

