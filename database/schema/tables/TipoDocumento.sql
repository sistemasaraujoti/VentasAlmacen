CREATE TABLE [dbo].[TipoDocumento] (
    [codocumento]          CHAR (2)     NOT NULL,
    [descripcionDocumento] VARCHAR (50) NULL,
    [estado]               CHAR (1)     NULL,
    [igv]                  MONEY        NULL,
    [codlocal]             CHAR (2)     NULL,
    [fechareg]             DATETIME     NULL,
    [fecmod]               DATETIME     NULL,
    [codusuario]           VARCHAR (20) NULL,
    PRIMARY KEY CLUSTERED ([codocumento] ASC)
);


GO

