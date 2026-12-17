CREATE proc usp_productos_insertar
@codbarras varchar(20),
@descripcionproductos varchar(50),
@concentracion varchar(20),
@codmarca char(4),
@codcategoria char(3),
@codunidad char(2),
@unidadesXcodunidad int,
@estado char(1),
@stockminimo int,
@stockmaximo int,
@preciocompra money,
@precioventa money,
@codlocal char(2),
@codusuario varchar(20),
@fecreg datetime,
@fecmod datetime
as

declare @codproducto char(7)
set @codproducto=(select isnull(('0000'+convert(char(4),max(codproducto+1))),'0001')from productos)
set @codproducto=RIGHT(ltrim(rtrim(@codproducto)),4)

insert into productos values(@codproducto,@codbarras,@descripcionproductos,@concentracion,@codmarca,@codcategoria,@codunidad,@unidadesXcodunidad,@estado,@stockminimo,@stockmaximo,@preciocompra,@precioventa,@codlocal,@codusuario,@fecreg,@fecmod )

GO

