CREATE proc [dbo].[usp_perfil_insertar]
@descripcionperfil varchar(50),
@codlocal char(2),
@estado char(1),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime 
as

declare @codperfil char(4)
set @codperfil=(select  isnull(('00'+ CONVERT(char(2), MAX(codperfil+1))),'01') from perfil)
set @codperfil= RIGHT(Ltrim(Rtrim(@codperfil)),2)

--select @codperfil

insert into perfil values(@codperfil,@descripcionperfil,@codusuario,@codlocal,@estado,@fecreg,@fecmod)

exec [usp_usuario_perfil_generar]@codperfil,@codusuario,@codlocal

GO

