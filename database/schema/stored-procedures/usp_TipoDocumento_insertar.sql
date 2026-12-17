CREATE proc [dbo].[usp_TipoDocumento_insertar]
@codocumento char(2),
@descripcionDocumento varchar(50),
@estado char(1),
@igv money,
@codlocal char(2),
@fechareg datetime,
@fecmod datetime,
@codusuario varchar(20)
as


insert into TipoDocumento values(@codocumento,@descripcionDocumento,@estado,@igv, @codlocal,@fechareg,@fecmod,@codusuario)

GO

