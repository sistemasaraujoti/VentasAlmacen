create proc usp_usuario_perfil_activos
@codperfil char(2),
@codlocal char(2)
as
select*from usuario_perfil where codperfil=@codperfil and codlocal=@codlocal
and estado='A'

GO

