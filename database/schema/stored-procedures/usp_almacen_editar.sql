CREATE proc [dbo].[usp_almacen_editar]
@codalmacen char(2), 
@descripcion varchar(50), 
@codlocal char(2), 
@estado char(1), 
@codusuario varchar(20), 
--@fecreg datetime, 
@fecmod datetime
as
update almacen set descripcion= isnull(@descripcion,descripcion),
					codlocal=ISNULL(@codlocal, codlocal),
					estado=ISNULL(@estado, estado),
					codusuario=isnull(@codusuario,codusuario),
					--fecreg=isnull(@fecreg, fecreg),
					fecmod=isnull(@fecmod,fecmod)
			where codalmacen=@codalmacen

			update almacen set estado='I' where codalmacen <>@codalmacen

			select [codalmacen], descripcion, [codlocal], [estado], [codusuario],
			convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from  almacen where codalmacen=@codalmacen

GO

