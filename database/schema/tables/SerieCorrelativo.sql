CREATE TABLE [dbo].[SerieCorrelativo] (
    [codocumento]      CHAR (2) NOT NULL,
    [numero_serie]     CHAR (3) NOT NULL,
    [numero_documento] CHAR (8) NULL,
    [codlocal]         CHAR (2) NOT NULL,
    [estado]           CHAR (1) NULL,
    [codusuario]       CHAR (8) NULL,
    [fecreg]           DATETIME NULL,
    [fecmod]           DATETIME NULL,
    CONSTRAINT [pk_SerieCorrelativo] PRIMARY KEY CLUSTERED ([codocumento] ASC, [numero_serie] ASC, [codlocal] ASC)
);


GO

