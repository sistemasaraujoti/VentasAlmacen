
CREATE proc usp_usuario_perfil_editar
@codperfil char(2),
@codmenu char(3),
@estado char(1),
@codusuario varchar(20),
@codlocal char(2)
as
update usuario_perfil set estado=@estado, codusuario=@codusuario, codlocal=@codlocal
where codperfil=@codperfil and codmenu=@codmenu

GO

