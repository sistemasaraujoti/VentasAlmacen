	create proc [dbo].[usp_TipoPago_lista_por_codigo]
			@codtipopago char(2)
			as
			select codtipopago, descripcionTipoPago, [codlocal], [estado], [codusuario], convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from TipoPago where codtipopago=@codtipopago

GO

