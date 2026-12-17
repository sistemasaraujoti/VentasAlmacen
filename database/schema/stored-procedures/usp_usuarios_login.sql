CREATE proc [dbo].[usp_usuarios_login]
@codusuario varchar(20),
@codperfil char(2),
@codlocal char(2),
@clave varchar(20)
as
select u.[codusuario], u.[codperfil], u.[codlocal],u.[apellidos], u.[nombres], u.[genero], u.[estado], u.[clave],p.descripcionperfil, u.[fereg], u.[fecmod] 
from usuarios u 
inner join perfil p
on u.codperfil=p.codperfil
where u.codusuario=@codusuario and u.clave=@clave and u.codlocal=@codlocal and u.codperfil=@codperfil

GO

