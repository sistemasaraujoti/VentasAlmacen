create proc [dbo].[usp_perfil_lista_por_codigo]
			@codperfil char(2)
			as
			select codperfil, descripcionperfil, [codlocal], [estado], [codusuario], convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from perfil where codperfil=@codperfil

GO

