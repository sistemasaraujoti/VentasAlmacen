	create proc usp_Categorias_lista_por_codigo
			@codcategoria char(3)
			as
			select [codcategoria], [descripcioncategoria], [codlocal], [estado], [codusuario], convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from categorias where codcategoria=@codcategoria

GO

