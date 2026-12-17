CREATE proc usp_usuarios_lista
as
select u.codusuario,u.apellidos,u.nombres,p.descripcionperfil, u.estado,u.genero,u.clave,u.codperfil, 
convert(char(10), u.fereg,103)as xfecreg,convert(char(10), u.fecmod,103)as xfecmod 
from usuarios u
inner join perfil p
on u.codperfil=p.codperfil

GO

