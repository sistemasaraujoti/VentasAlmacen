	create proc [dbo].[usp_almacen_insertar]
@descripcion varchar(50),
@codlocal char(2),
@estado char(1),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime 
as

declare @codalmacen char(5)
set @codalmacen=(select  isnull(('00'+ CONVERT(char(2), MAX(codalmacen+1))),'01') from almacen)
set @codalmacen= RIGHT(Ltrim(Rtrim(@codalmacen)),2)

insert into almacen values(@codalmacen,@descripcion,@codlocal,@estado,@codusuario,@fecreg,@fecmod)

GO

