CREATE proc [dbo].[usp_usuario_perfil_generar]
@codperfil char(2),
@codusuario varchar(20),
@codlocal char(2)
as
insert into usuario_perfil select @codperfil,codmenu,'I',@codusuario,@codlocal from MENU

GO

