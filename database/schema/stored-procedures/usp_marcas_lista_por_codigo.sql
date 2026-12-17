	create proc [dbo].[usp_marcas_lista_por_codigo]
			@codmarca char(4)
			as
			select [codmarca], [descripcionmarca], [codlocal], [estado], [codusuario], convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from marcas where codmarca=@codmarca

GO

