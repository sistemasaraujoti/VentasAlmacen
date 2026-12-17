create proc [dbo].[usp_marcas_insertar]
@descripcionmarca varchar(50),
@codlocal char(2),
@estado char(1),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime 
as

declare @codmarca char(7)
set @codmarca=(select  isnull(('0000'+ CONVERT(char(4), MAX(codmarca+1))),'0001') from marcas)
set @codmarca= RIGHT(Ltrim(Rtrim(@codmarca)),4)

insert into marcas values(@codmarca,@descripcionmarca,@codlocal,@estado,@codusuario,@fecreg,@fecmod)

GO

