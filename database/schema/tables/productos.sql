CREATE TABLE [dbo].[productos] (
    [codproducto]          CHAR (4)     NOT NULL,
    [codbarras]            VARCHAR (20) NULL,
    [descripcionproductos] VARCHAR (50) NULL,
    [concentracion]        VARCHAR (20) NULL,
    [codmarca]             CHAR (4)     NULL,
    [codcategoria]         CHAR (3)     NULL,
    [codunidad]            CHAR (2)     NULL,
    [unidadesXcodunidad]   INT          NULL,
    [estado]               CHAR (1)     NULL,
    [stockminimo]          INT          NULL,
    [stockmaximo]          INT          NULL,
    [preciocompra]         MONEY        NULL,
    [precioventa]          MONEY        NULL,
    [codlocal]             CHAR (2)     NULL,
    [codusuario]           VARCHAR (20) NULL,
    [fecreg]               DATETIME     NULL,
    [fecmod]               DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codproducto] ASC)
);


GO

