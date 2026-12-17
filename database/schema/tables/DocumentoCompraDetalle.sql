CREATE TABLE [dbo].[DocumentoCompraDetalle] (
    [codocumento]      CHAR (2)     NOT NULL,
    [numero_serie]     CHAR (3)     NOT NULL,
    [numero_documento] CHAR (8)     NOT NULL,
    [indice]           VARCHAR (4)  NOT NULL,
    [codproveedor]     VARCHAR (11) NOT NULL,
    [codbarras]        VARCHAR (20) NULL,
    [codmarca]         CHAR (4)     NULL,
    [codcategoria]     CHAR (3)     NULL,
    [codunidad]        CHAR (2)     NULL,
    [codproducto]      CHAR (4)     NULL,
    [cantindad]        INT          NULL,
    [preciocompra]     MONEY        NULL,
    [fec_emision]      DATETIME     NULL,
    [HoraEmision]      CHAR (8)     NULL,
    [fec_reg]          DATETIME     NULL,
    [codlocal]         CHAR (2)     NOT NULL,
    [codusuario]       VARCHAR (20) NULL,
    CONSTRAINT [pk_DocumentoCompraDetalle] PRIMARY KEY CLUSTERED ([codocumento] ASC, [numero_serie] ASC, [numero_documento] ASC, [indice] ASC, [codproveedor] ASC, [codlocal] ASC)
);


GO

create trigger InsertarProductos
on DocumentoCompraDetalle
after insert
as
begin

	declare @codbarras varchar(20)
	declare @codmarca char(4)
	declare @codcategoria char(3)
	declare @codunidad char(2)
	declare @codproducto char(4)
	declare @codlocal char(2)
	declare @preciocompra money
	declare @precioventa money
	declare @codusuario varchar(20)
	declare @stock int
	
	declare @codalmacen char(2)
	set @codalmacen=(select codalmacen from almacen where estado='A')

	set @codbarras=(select codbarras from inserted)
	set @codmarca=(select codmarca from inserted)
	set @codcategoria=(select codcategoria from inserted)
	set @codunidad=(select codunidad from inserted)
	set @codproducto=(select codproducto from inserted)
	set @codlocal=(select codlocal from inserted)
	set @preciocompra=(select preciocompra from inserted)
	set @codusuario=(select codusuario from inserted)
	set @stock=(select cantindad from inserted)

	set @precioventa=(select precioventa from productos where codproducto=@codproducto)

if exists(select 1 from AlmacenDetalle where codalmacen=@codalmacen
			and codproducto=@codproducto and codcategoria=@codcategoria
			and codmarca=@codmarca and codunidad=@codunidad
			and codlocal=@codlocal)
			begin
				update AlmacenDetalle set
				codcategoria=@codcategoria,
				codmarca=@codmarca,
				codunidad=@codunidad,
				stock=stock+@stock,
				preciocompra=@preciocompra,
				precioventa=@precioventa,
				codusuario=@codusuario,
				fecmod=(select fecmod from inserted)
				where codalmacen=@codalmacen and
						codproducto=@codproducto and
						codlocal=@codlocal
			end
			else
			begin
				insert into AlmacenDetalle values(@codalmacen,@codproducto,@codcategoria,@codmarca,@codunidad,@codlocal,@stock,@preciocompra,@precioventa,@codusuario,GETDATE(),GETDATE())
			end


end

GO

