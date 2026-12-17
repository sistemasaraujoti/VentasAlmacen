CREATE TABLE [dbo].[almacen] (
    [codalmacen]  CHAR (2)     NOT NULL,
    [descripcion] VARCHAR (50) NULL,
    [codlocal]    CHAR (2)     NULL,
    [estado]      CHAR (1)     NULL,
    [codusuario]  VARCHAR (20) NULL,
    [fecreg]      DATETIME     NULL,
    [fecmod]      DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codalmacen] ASC)
);


GO

CREATE trigger t_almacen_insertar
on almacen
after insert
as

declare @row int
set @row = (select count(*)from almacen)

if (@row=1)
begin
update almacen set estado='A' 
end
else
begin
declare @codalmacen char(2)
set @codalmacen =( select codalmacen from inserted )
update almacen set estado='I' where codalmacen=@codalmacen
end

GO

