CREATE TABLE [dbo].[marcas] (
    [codmarca]         CHAR (4)     NOT NULL,
    [descripcionmarca] VARCHAR (50) NULL,
    [codlocal]         CHAR (2)     NULL,
    [estado]           CHAR (1)     NULL,
    [codusuario]       VARCHAR (20) NULL,
    [fecreg]           DATETIME     NULL,
    [fecmod]           DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codmarca] ASC)
);


GO

