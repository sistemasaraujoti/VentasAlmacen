CREATE TABLE [dbo].[Inventario] (
    [codinventario] CHAR (8)     NOT NULL,
    [codproducto]   CHAR (4)     NOT NULL,
    [codcategoria]  CHAR (3)     NOT NULL,
    [codmarca]      CHAR (4)     NOT NULL,
    [codunidad]     CHAR (2)     NOT NULL,
    [codlocal]      CHAR (2)     NOT NULL,
    [stock]         INT          NULL,
    [codusuario]    VARCHAR (20) NULL,
    [fecreg]        DATETIME     NULL,
    [fecmod]        DATETIME     NULL,
    CONSTRAINT [pk_Inventario] PRIMARY KEY CLUSTERED ([codinventario] ASC, [codproducto] ASC, [codcategoria] ASC, [codmarca] ASC, [codunidad] ASC, [codlocal] ASC)
);


GO

