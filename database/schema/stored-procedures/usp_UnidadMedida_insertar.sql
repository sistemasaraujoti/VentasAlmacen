	CREATE proc [dbo].[usp_UnidadMedida_insertar]
@descripcionunidadmedida varchar(50),
@codlocal char(2),
@estado char(1),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime 
as

declare @codunidad char(5)
set @codunidad=(select  isnull(('00'+ CONVERT(char(2), MAX(codunidad+1))),'01') from UnidadMedida)
set @codunidad= RIGHT(Ltrim(Rtrim(@codunidad)),2)

insert into UnidadMedida values(@codunidad,@descripcionunidadmedida,@codlocal,@estado,@codusuario,@fecreg,@fecmod)

GO

