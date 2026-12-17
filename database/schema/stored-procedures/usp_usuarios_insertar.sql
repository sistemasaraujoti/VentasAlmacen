create proc usp_usuarios_insertar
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
insert into usuarios(codusuario ,codperfil ,codlocal ,apellidos ,nombres ,genero ,estado ,clave ,fereg ,fecmod )
 values
(@codusuario ,@codperfil ,@codlocal ,@apellidos ,@nombres ,@genero ,@estado ,@clave ,@fereg ,@fecmod )

GO

