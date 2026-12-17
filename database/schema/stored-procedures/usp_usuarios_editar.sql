create proc usp_usuarios_editar
@codusuario varchar(20),
@codperfil char(2),
@codlocal char(2),
@apellidos varchar(100),
@nombres varchar(100),
@genero char(1),
@estado char(1),
@clave varchar(20),
@fereg datetime,
@fecmod datetime
 as
update usuarios set
codperfil = ISNULL(@codperfil , codperfil),
codlocal = ISNULL(@codlocal , codlocal),
apellidos = ISNULL(@apellidos , apellidos),
nombres = ISNULL(@nombres , nombres),
genero = ISNULL(@genero , genero),
estado = ISNULL(@estado , estado),
clave = ISNULL(@clave , clave),
fereg = ISNULL(@fereg , fereg),
fecmod = ISNULL(@fecmod , fecmod)
where
codusuario = @codusuario

GO

