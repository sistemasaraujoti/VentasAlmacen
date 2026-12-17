	CREATE proc [dbo].[usp_TipoPago_insertar]
@descripcionTipoPago varchar(50),
@codlocal char(2),
@estado char(1),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime 
as

declare @codtipopago char(5)
set @codtipopago=(select  isnull(('00'+ CONVERT(char(2), MAX(codtipopago+1))),'01') from TipoPago)
set @codtipopago= RIGHT(Ltrim(Rtrim(@codtipopago)),2)

insert into TipoPago (codtipopago,descripcionTipoPago,codlocal,estado,codusuario,fecreg,fecmod) 
		values(@codtipopago,@descripcionTipoPago,@codlocal,@estado,@codusuario,@fecreg,@fecmod)

GO

