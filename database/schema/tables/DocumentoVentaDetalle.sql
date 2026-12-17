CREATE TABLE [dbo].[DocumentoVentaDetalle] (
    [codocumento]      CHAR (2)     NOT NULL,
    [numero_serie]     CHAR (3)     NOT NULL,
    [numero_documento] CHAR (8)     NOT NULL,
    [indice]           VARCHAR (4)  NOT NULL,
    [codbarras]        VARCHAR (20) NULL,
    [codmarca]         CHAR (4)     NULL,
    [codcategoria]     CHAR (3)     NULL,
    [codunidad]        CHAR (2)     NULL,
    [codproducto]      CHAR (4)     NULL,
    [cantidad]         INT          NULL,
    [precioventa]      MONEY        NULL,
    [fec_emision]      DATETIME     NULL,
    [HoraEmision]      CHAR (8)     NULL,
    [fec_reg]          DATETIME     NULL,
    [codlocal]         CHAR (2)     NOT NULL,
    [codusuario]       VARCHAR (20) NULL,
    CONSTRAINT [pk_DocumentoVentaDetalle] PRIMARY KEY CLUSTERED ([codocumento] ASC, [numero_serie] ASC, [numero_documento] ASC, [indice] ASC, [codlocal] ASC)
);


GO

CREATE trigger T_ActualizaStock
on DocumentoVentaDetalle
after insert
as
declare @codproducto char(4)
declare @cantidad int
set @codproducto=(select codproducto from inserted)
set @cantidad=(select cantidad from inserted)

update ad set ad.stock=ad.stock-@cantidad
from AlmacenDetalle ad 
inner join almacen a
on a.codalmacen=ad.codalmacen
and a.estado='A'
where ad.codproducto=@codproducto
--select*from AlmacenDetalle

GO

