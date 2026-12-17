create proc usp_perfil_lista
as
select codperfil,descripcionperfil,codusuario,codlocal,estado,
convert(char(10),fecreg,103)as xfecreg,convert(char(10), fecmod,103)as xfecmod from perfil

GO

