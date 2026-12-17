	create proc [dbo].[usp_almacen_lista_por_codigo]
			@codalmacen char(2)
			as
			select codalmacen, descripcion, [codlocal], [estado], [codusuario], convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from almacen where codalmacen=@codalmacen

GO

