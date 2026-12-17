CREATE proc [dbo].[usp_menu_listahijo_local]
@codusuario varchar(20),
@codlocal char(2),
@codperfil char(2)
as
select up.codmenu,m.nombremenu, m.nivel,m.url,up.estado, u.codusuario  from usuarios u
inner join usuario_perfil up
on u.codperfil=up.codperfil
inner join MENU m
on up.codmenu=m.codmenu
and u.codusuario=@codusuario and m.nivel='2'
and up.codperfil=@codperfil
and up.codlocal=@codlocal

GO

