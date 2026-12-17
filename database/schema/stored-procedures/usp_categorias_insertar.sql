CREATE proc usp_categorias_insertar
@descripcioncategoria varchar(50),
@codlocal char(2),
@estado char(1),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime 
as

declare @codcategoria char(6)
set @codcategoria=(select  isnull(('000'+ CONVERT(char(3), MAX(codcategoria+1))),'001') from categorias)
set @codcategoria= RIGHT(Ltrim(Rtrim(@codcategoria)),3)

insert into categorias values(@codcategoria,@descripcioncategoria,@codlocal,@estado,@codusuario,@fecreg,@fecmod)

GO

