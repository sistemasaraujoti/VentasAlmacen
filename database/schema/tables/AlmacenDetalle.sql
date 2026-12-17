CREATE TABLE [dbo].[AlmacenDetalle] (
    [codalmacen]   CHAR (2)     NOT NULL,
    [codproducto]  CHAR (4)     NOT NULL,
    [codcategoria] CHAR (3)     NULL,
    [codmarca]     CHAR (4)     NULL,
    [codunidad]    CHAR (2)     NULL,
    [codlocal]     CHAR (2)     NOT NULL,
    [stock]        INT          NULL,
    [preciocompra] MONEY        NULL,
    [precioventa]  MONEY        NULL,
    [codusuario]   VARCHAR (20) NULL,
    [fecreg]       DATETIME     NULL,
    [fecmod]       DATETIME     NULL,
    CONSTRAINT [pk_almacendetalle] PRIMARY KEY CLUSTERED ([codalmacen] ASC, [codproducto] ASC, [codlocal] ASC)
);


GO

create trigger T_AlmacenDetalle
on AlmacenDetalle
for insert
as
--declare @codalmacen char(2)
declare @codproducto  char(4)
declare @codcategoria char(3)
declare @codmarca char(4)
declare @codunidad char(2)
declare @codlocal char(2)
declare @fecreg datetime
declare @codusuario varchar(20)

--set @codalmacen=(select codalmacen from inserted)
set @codproducto=(select codproducto from inserted)
set @codcategoria=(select codcategoria from inserted)
set @codmarca=(select codmarca from inserted)
set @codunidad=(select codunidad from inserted)
set @codlocal=(select codlocal from inserted)
set @fecreg=(select fecreg from inserted)
set @codusuario=(select codusuario from inserted)

if exists(select 1 from Inventario where codinventario=convert(char(8),@fecreg,112) and codproducto=@codproducto
		and codcategoria=@codcategoria and codmarca=@codmarca and codunidad=@codunidad and codlocal=@codlocal)
		begin
			update Inventario set stock=0,codusuario=@codusuario,fecreg=@fecreg, fecmod=@fecreg
			where codinventario=convert(char(8),@fecreg,112) and codproducto=@codproducto
		and codcategoria=@codcategoria and codmarca=@codmarca and codunidad=@codunidad and codlocal=@codlocal
		end
		else
		begin
			insert into Inventario values(convert(char(8),@fecreg,112),@codproducto,@codcategoria,@codmarca,@codunidad,@codlocal,0,@codusuario,@fecreg,@fecreg)
		end

GO

