CREATE proc usp_usuario_perfil_insertar
@codperfil char(2),
@codmenu char(3),
@estado char(1),
@codusuario varchar(20),
@codlocal char(2)
as

insert into usuario_perfil select @codperfil, codmenu,'I',@codusuario,'01' from MENU

GO

