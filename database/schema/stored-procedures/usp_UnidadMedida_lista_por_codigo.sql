
	create proc [dbo].[usp_UnidadMedida_lista_por_codigo]
			@codunidad char(2)
			as
			select [codunidad], [descripcionunidadmedida], [codlocal], [estado], [codusuario], convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from UnidadMedida where codunidad=@codunidad

GO

