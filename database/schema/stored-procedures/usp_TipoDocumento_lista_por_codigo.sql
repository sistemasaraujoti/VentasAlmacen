		CREATE proc [dbo].[usp_TipoDocumento_lista_por_codigo]
			@codocumento char(2)
			as
			select codocumento, descripcionDocumento, [codlocal], [estado],igv, [codusuario], convert(char(10),fechareg,103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from TipoDocumento where codocumento=@codocumento

GO

