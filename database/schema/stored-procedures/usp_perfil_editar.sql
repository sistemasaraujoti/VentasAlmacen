			CREATE proc [dbo].[usp_perfil_editar]
@codperfil char(2), 
@descripcionperfil varchar(50), 
@codlocal char(2), 
@estado char(1), 
@codusuario varchar(20), 
--@fecreg datetime, 
@fecmod datetime
as
update perfil set descripcionperfil= isnull(@descripcionperfil,descripcionperfil),
					codlocal=ISNULL(@codlocal, codlocal),
					estado=ISNULL(@estado, estado),
					codusuario=isnull(@codusuario,codusuario),
					--fecreg=isnull(@fecreg, fecreg),
					fecmod=isnull(@fecmod,fecmod)
			where codperfil=@codperfil

			select codperfil, descripcionperfil, [codlocal], [estado], [codusuario],
			convert(char(10),[fecreg],103)as xfecreg,convert(char(10), [fecmod],103)as xfecmod
			from  perfil where codperfil=@codperfil

GO

